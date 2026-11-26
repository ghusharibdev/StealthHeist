using UnityEngine;
using UnityEngine.Events;

public class DetectionManager : MonoBehaviour
{
    public static DetectionManager Instance;

    [Range(0f, 100f)] public float suspicion;
    public float decayPerSecond = 5f;
    public float decayDelay = 0.1f;

    [Header("Legacy - Ignored By UIManager, Kept For Compatibility")]
    public UnityEvent<float> OnSuspicionChanged;

    private float lastSeenTime = -999f;
    private bool caught;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        suspicion = 0f;
        caught = false;
        lastSeenTime = -999f;
    }

    public void AddSuspicion(float amount)
    {
        if (caught) return;
        lastSeenTime = Time.time;
        SetSuspicion(suspicion + amount);

        if (suspicion >= 100f)
        {
            caught = true;
            if (GameManager.Instance != null)
                GameManager.Instance.OnPlayerCaught();
            else
                Debug.Log("Player caught (no GameManager in this scene)");
        }
    }

    public void ReduceSuspicion(float amount)
    {
        if (caught) return;
        SetSuspicion(suspicion - amount);
    }

    private void Update()
    {
        if (!caught && Time.time - lastSeenTime > decayDelay && suspicion > 0f)
            ReduceSuspicion(decayPerSecond * Time.deltaTime);
    }

    private void SetSuspicion(float value)
    {
        suspicion = Mathf.Clamp(value, 0f, 100f);
        OnSuspicionChanged?.Invoke(suspicion);
    }

    [ContextMenu("Test Add 30")]
    private void TestAdd() { AddSuspicion(30f); }
}