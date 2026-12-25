using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum PacketType { Access, Security }

// Optional Level 2 hack beside the Security Console. Catch green access packets, avoid black
// security packets. Three greens disable the vault floor sensor for 20 gameplay seconds.
// The panel UI is built in code, so the only wiring is the sensor and the console light.
public sealed class VaultBypassTerminal : MonoBehaviour, IInteractable
{
    private sealed class Packet
    {
        public PacketType type;
        public RectTransform rect;
        public float age;
    }

    [SerializeField] private VaultFloorSensor vaultSensor;
    [Tooltip("Object with the Script Machine graph. Receives Custom Events 'BypassStarted' and 'BypassExpired'.")]
    [SerializeField] private GameObject consoleLight;

    [Header("Mini-game")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float packetLifetime = 2.5f;
    [SerializeField, Range(0f, 1f)] private float accessChance = 0.6f;
    [SerializeField] private float cursorSpeed = 450f;
    [SerializeField] private int accessToBypass = 3;

    [Header("Bypass")]
    [SerializeField] private float bypassDuration = 20f;

    private const int PointsPerAccess = 10;
    private const int IntegrityLoss = 20;
    private const float CursorSize = 56f;
    private const float PacketSize = 44f;
    private static readonly Vector2 PanelSize = new(900f, 520f);

    private readonly List<Packet> packets = new();
    private bool open;
    private bool completed;
    private bool bypassActive;
    private float bypassLeft;
    private int points;
    private int integrity;
    private int accessCaught;
    private float spawnTimer;

    private PlayerController playerMovement;
    private PlayerInteraction playerInteraction;
    private CoinThrow coinThrow;

    private GameObject canvasRoot;
    private RectTransform panel;
    private RectTransform cursor;
    private TextMeshProUGUI status;
    private TextMeshProUGUI countdown;

    public bool IsAvailable => !completed && !open;

    // True while the hack panel is open. The player is frozen during the mini-game,
    // so guards and security cameras ignore them until it closes (see GuardVision, SecurityCamera).
    public static bool IsHacking { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => IsHacking = false;

    private void OnDisable()
    {
        if (open)
            IsHacking = false;
    }

    public void Interact()
    {
        if (!IsAvailable)
            return;
        BuildUi();
        ResetAttempt();
        open = true;
        IsHacking = true;
        panel.gameObject.SetActive(true);
        SetPlayerControl(false);
        MobileInput.ResetFrame();
    }

    public void Close()
    {
        if (!open)
            return;
        open = false;
        IsHacking = false;
        ResetAttempt();
        panel.gameObject.SetActive(false);
        SetPlayerControl(true);
    }

    private void Update()
    {
        // Scaled time: pause (timeScale 0) freezes both the countdown and the mini-game.
        float dt = Time.deltaTime;

        if (bypassActive)
        {
            bypassLeft -= dt;
            countdown.text = $"Vault sensor offline  {Mathf.CeilToInt(Mathf.Max(0f, bypassLeft))}s";
            if (bypassLeft <= 0f)
                ExpireBypass();
        }

        if (!open)
            return;
        if (GameManager.Instance != null && GameManager.Instance.isMissionOver)
        {
            Close();
            return;
        }
        if (dt <= 0f)
            return;

        // Resuming from pause re-enables movement, so hold the player still every frame.
        SetPlayerControl(false);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        MoveCursor(dt);
        spawnTimer += dt;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer -= spawnInterval;
            SpawnPacket();
        }
        UpdatePackets(dt);

        if (integrity <= 0)
        {
            ResetAttempt();
            status.text = "Integrity lost. Terminal reset.";
        }
        else if (accessCaught >= accessToBypass)
        {
            completed = true;
            Close();
            StartBypass();
        }
    }

    // ---------- Mini-game ----------

    private void MoveCursor(float dt)
    {
        // Keyboard (WASD / arrows) on PC, the on-screen joystick on touch.
        var input = new Vector2(Input.GetAxisRaw("Horizontal") + MobileInput.Horizontal,
            Input.GetAxisRaw("Vertical") + MobileInput.Vertical);
        input = Vector2.ClampMagnitude(input, 1f);

        Vector2 limit = PanelSize * 0.5f - Vector2.one * (CursorSize * 0.5f);
        Vector2 pos = cursor.anchoredPosition + input * (cursorSpeed * dt);
        cursor.anchoredPosition = new Vector2(Mathf.Clamp(pos.x, -limit.x, limit.x),
            Mathf.Clamp(pos.y, -limit.y, limit.y));
    }

    private void SpawnPacket()
    {
        var type = Random.value < accessChance ? PacketType.Access : PacketType.Security;
        Vector2 limit = PanelSize * 0.5f - Vector2.one * PacketSize;
        Vector2 pos;
        int tries = 0;
        do
        {
            pos = new Vector2(Random.Range(-limit.x, limit.x), Random.Range(-limit.y, limit.y));
        } while (++tries < 10 && (pos - cursor.anchoredPosition).sqrMagnitude < 140f * 140f);

        var rect = CreateBox(type == PacketType.Access ? "Access Packet" : "Security Packet", panel,
            Vector2.one * PacketSize,
            type == PacketType.Access ? new Color(0.2f, 0.95f, 0.45f) : new Color(0.02f, 0.02f, 0.02f));
        if (type == PacketType.Security)
            rect.gameObject.AddComponent<Outline>().effectColor = new Color(1f, 0.25f, 0.2f);
        rect.anchoredPosition = pos;
        cursor.SetAsLastSibling();
        packets.Add(new Packet { type = type, rect = rect });
    }

    private void UpdatePackets(float dt)
    {
        float catchDistance = (CursorSize + PacketSize) * 0.5f;
        for (int i = packets.Count - 1; i >= 0; i--)
        {
            var packet = packets[i];
            packet.age += dt;
            bool touched = (packet.rect.anchoredPosition - cursor.anchoredPosition).sqrMagnitude <
                           catchDistance * catchDistance;

            if (touched && packet.type == PacketType.Access)
            {
                points += PointsPerAccess;
                accessCaught++;
            }
            else if (touched || (packet.age >= packetLifetime && packet.type == PacketType.Access))
                integrity -= IntegrityLoss; // touched a security packet, or let an access packet expire
            else if (packet.age < packetLifetime)
                continue;

            Destroy(packet.rect.gameObject);
            packets.RemoveAt(i);
            RefreshStatus();
        }
    }

    private void ResetAttempt()
    {
        foreach (var packet in packets)
            if (packet.rect != null)
                Destroy(packet.rect.gameObject);
        packets.Clear();
        points = 0;
        integrity = 100;
        accessCaught = 0;
        spawnTimer = spawnInterval * 0.5f;
        if (cursor != null)
            cursor.anchoredPosition = Vector2.zero;
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        if (status != null)
            status.text = $"Points {points}   Integrity {integrity}   Access {accessCaught}/{accessToBypass}";
    }

    // ---------- Bypass ----------

    private void StartBypass()
    {
        if (vaultSensor != null)
            vaultSensor.enabled = false;
        bypassActive = true;
        bypassLeft = bypassDuration;
        countdown.gameObject.SetActive(true);
        GameManager.Instance?.RecordBypass();
        if (consoleLight != null)
            CustomEvent.Trigger(consoleLight, "BypassStarted");
        UIManager.Instance?.ShowMessage("Vault floor sensor bypassed.");
    }

    // Runs once per bypass: the flag is cleared before the sensor comes back.
    private void ExpireBypass()
    {
        bypassActive = false;
        if (vaultSensor != null)
            vaultSensor.enabled = true;
        countdown.gameObject.SetActive(false);
        if (consoleLight != null)
            CustomEvent.Trigger(consoleLight, "BypassExpired");
        UIManager.Instance?.ShowMessage("Vault floor sensor back online.");
    }

    private void SetPlayerControl(bool on)
    {
        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerController>();
            if (playerMovement != null)
            {
                playerInteraction = playerMovement.GetComponent<PlayerInteraction>();
                coinThrow = playerMovement.GetComponent<CoinThrow>();
            }
        }
        if (playerMovement != null && playerMovement.enabled != on)
            playerMovement.enabled = on;
        if (playerInteraction != null && playerInteraction.enabled != on)
            playerInteraction.enabled = on;
        if (coinThrow != null && coinThrow.enabled != on)
            coinThrow.enabled = on;
    }

    // ---------- UI built in code ----------

    private void BuildUi()
    {
        if (canvasRoot != null)
            return;

        canvasRoot = new GameObject("Vault Terminal Canvas", typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasRoot.transform.SetParent(transform, false);
        var canvas = canvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = canvasRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        var root = (RectTransform)canvasRoot.transform;

        panel = CreateBox("Terminal Panel", root, PanelSize, new Color(0.1f, 0.14f, 0.2f, 0.95f));
        panel.gameObject.AddComponent<Outline>().effectColor = new Color(0.3f, 0.8f, 1f);

        var title = CreateText("Title", panel, "BYPASS VAULT SENSOR  ·  catch green, avoid black", 30f);
        title.rectTransform.anchoredPosition = new Vector2(0f, PanelSize.y * 0.5f + 30f);
        status = CreateText("Status", panel, "", 28f);
        status.rectTransform.anchoredPosition = new Vector2(0f, -PanelSize.y * 0.5f - 30f);

        var closeRect = CreateBox("Close", panel, new Vector2(70f, 70f), new Color(0.6f, 0.15f, 0.15f));
        closeRect.anchoredPosition = new Vector2(PanelSize.x * 0.5f + 50f, PanelSize.y * 0.5f - 35f);
        closeRect.gameObject.AddComponent<Button>().onClick.AddListener(Close);
        CreateText("X", closeRect, "X", 36f);

        cursor = CreateBox("Cursor", panel, Vector2.one * CursorSize, new Color(0.3f, 0.8f, 1f, 0.85f));
        cursor.GetComponent<Image>().raycastTarget = false;

        countdown = CreateText("Bypass Countdown", root, "", 34f);
        countdown.rectTransform.anchoredPosition = new Vector2(0f, 380f);
        countdown.color = new Color(0.3f, 1f, 0.5f);
        countdown.gameObject.SetActive(false);

        panel.gameObject.SetActive(false);
    }

    private static RectTransform CreateBox(string name, Transform parent, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        var rect = (RectTransform)go.transform;
        rect.sizeDelta = size;
        return rect;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        ((RectTransform)go.transform).sizeDelta = new Vector2(1200f, 60f);
        return label;
    }
}
