using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// A compact, responsive action cluster within the HUD's CanvasSafeArea.
[RequireComponent(typeof(RectTransform))]
public sealed class MobileActionPanel : MonoBehaviour
{
    public static readonly Color RestingColor = new(0.055f, 0.11f, 0.15f, 0.96f);
    public static readonly Color ActiveColor = new(0.08f, 0.43f, 0.31f, 0.98f);
    private static readonly Color PrimaryColor = new(0.05f, 0.31f, 0.35f, 0.98f);
    private static readonly Color BorderColor = new(0.25f, 0.66f, 0.62f, 0.85f);
    private RectTransform panel;
    private Vector2 previousSize = new(-1f, -1f);
    private Button sprint, crouch, interact, toss;
    private bool previousSprint, previousCrouch;
    private readonly Dictionary<Button, Image> icons = new();

    private void Awake()
    {
        panel = (RectTransform)transform;
        sprint = Find("SprintButton");
        crouch = Find("CrouchButton");
        interact = Find("InteractButton");
        toss = Find("ThrowButton");
        Place(sprint, new Vector2(98f, 168f));
        Place(toss, new Vector2(290f, 168f));
        Place(crouch, new Vector2(98f, 56f));
        Place(interact, new Vector2(290f, 56f));
        Style(sprint); Style(crouch); Style(interact); Style(toss);
        AddIcon(sprint, "Sprint");
        AddIcon(crouch, "Crouch");
        AddIcon(interact, "Interact");
        AddIcon(toss, "Throw");
        Draw();
        Layout();
    }

    private Button Find(string name)
    {
        var child = transform.Find(name);
        return child != null ? child.GetComponent<Button>() : null;
    }

    private static void Place(Button button, Vector2 position)
    {
        if (button == null) return;
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(180f, 96f);
        rect.localScale = Vector3.one;
    }

    private static void Style(Button button)
    {
        if (button == null) return;
        var image = button.GetComponent<Image>();
        image.color = RestingColor;
        image.raycastTarget = true;
        var border = button.GetComponent<Outline>();
        if (border == null) border = button.gameObject.AddComponent<Outline>();
        border.effectColor = BorderColor;
        border.effectDistance = new Vector2(1.5f, -1.5f);
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(0.9f, 1f, 0.96f),
            pressedColor = new Color(0.6f, 0.83f, 0.8f),
            selectedColor = Color.white,
            disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.45f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
        var label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null) return;
        label.color = new Color(0.94f, 0.99f, 0.98f);
        label.fontSize = 26f;
        label.enableAutoSizing = false;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = true;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(8f, 6f);
        label.rectTransform.offsetMax = new Vector2(-8f, -6f);
    }

    private void AddIcon(Button button, string name)
    {
        if (button == null) return;
        var sprite = Resources.Load<Sprite>("MobileIcons/" + name);
        // Retain the usable text button until its image has been imported.
        if (sprite == null) return;
        var go = new GameObject("Action Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = button.gameObject.layer;
        go.transform.SetParent(button.transform, false);
        var icon = go.GetComponent<Image>();
        icon.sprite = sprite;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        icon.color = new Color(0.94f, 0.99f, 0.98f);
        icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        icon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        icon.rectTransform.anchoredPosition = Vector2.zero;
        icon.rectTransform.sizeDelta = new Vector2(68f, 68f);
        icons[button] = icon;
        var label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // The transparent camera-drag surface must remain behind these targets.
        transform.SetAsLastSibling();
        if (panel != null) { Draw(); Layout(); }
    }

    private void LateUpdate()
    {
        Layout();
        if (previousSprint != MobileInput.SprintHeld || previousCrouch != MobileInput.CrouchHeld)
            Draw();
    }

    private void Layout()
    {
        if (!(transform.parent is RectTransform parent) || panel == null) return;
        var size = parent.rect.size;
        if (size.x <= 0f || size.y <= 0f || size == previousSize) return;
        previousSize = size;
        const float inset = 32f;
        // Fit inside the lower-right portion of the safe area, including small phones.
        float scale = Mathf.Clamp01(Mathf.Min((size.x * 0.48f - inset * 2f) / 388f,
            (size.y * 0.48f - inset * 2f) / 224f));
        panel.anchorMin = panel.anchorMax = new Vector2(1f, 0f);
        panel.pivot = new Vector2(1f, 0f);
        panel.anchoredPosition = new Vector2(-inset, inset);
        panel.sizeDelta = new Vector2(388f, 224f);
        panel.localScale = Vector3.one * scale;
    }

    private void Draw()
    {
        previousSprint = MobileInput.SprintHeld;
        previousCrouch = MobileInput.CrouchHeld;
        Set(sprint, "SPRINT", previousCrouch ? "STAND TO SPRINT" :
            previousSprint ? "ON - TAP TO WALK" : "OFF - TAP TO TOGGLE", previousSprint);
        Set(crouch, "CROUCH", previousCrouch ? "ON - TAP TO STAND" : "OFF - TAP TO TOGGLE", previousCrouch);
        Set(interact, "INTERACT", "USE / COLLECT", false, true);
        Set(toss, "THROW", "DISTRACT GUARDS", false);
    }

    private void Set(Button button, string title, string subtitle, bool active, bool primary = false)
    {
        if (button == null) return;
        button.GetComponent<Image>().color = active ? ActiveColor : primary ? PrimaryColor : RestingColor;
        if (icons.TryGetValue(button, out var icon))
        {
            bool blocked = button == sprint && MobileInput.CrouchHeld;
            icon.color = blocked ? new Color(0.55f, 0.66f, 0.66f, 0.55f) : new Color(0.94f, 0.99f, 0.98f);
            return;
        }
        var label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.text = title + "\n<size=13><color=#C0D7D3>" + subtitle + "</color></size>";
    }
}
