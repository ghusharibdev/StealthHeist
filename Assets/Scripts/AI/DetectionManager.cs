using UnityEngine;
using UnityEngine.Events;

public class DetectionManager : MonoBehaviour
{
    public static DetectionManager Instance;

    [Range(0f, 100f)] public float suspicion;
    public float decayPerSecond = 5f;
    public float decayDelay = 0.1f;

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
    }

    // Callers pass rate * Time.deltaTime (e.g. guard: 25 * Time.deltaTime)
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
        // nobody saw the player recently -> decay 5 per second
        if (!caught && Time.time - lastSeenTime > decayDelay && suspicion > 0f)
            ReduceSuspicion(decayPerSecond * Time.deltaTime);
    }

    private void SetSuspicion(float value)
    {
        suspicion = Mathf.Clamp(value, 0f, 100f);
        OnSuspicionChanged?.Invoke(suspicion);
    }

    // Right-click the component header in Inspector to test without a guard
    [ContextMenu("Test Add 30")]
    private void TestAdd() { AddSuspicion(30f); }
}