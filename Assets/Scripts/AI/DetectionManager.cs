using UnityEngine;
using UnityEngine.Events;

public enum DetectionCue { None, Sprint, FloorSensor, Camera, Guard }

public class DetectionManager : MonoBehaviour
{
    public static DetectionManager Instance;

    // Shared alarm threshold: MuseumAlarm sounds here and the run summary latches its alarm flag here.
    public const float AlarmThreshold = 50f;

    [Range(0f, 100f)] public float suspicion;
    public float decayPerSecond = 5f;
    public float decayDelay = 0.1f;

    [Header("Legacy - Ignored By UIManager, Kept For Compatibility")]
    public UnityEvent<float> OnSuspicionChanged;

    private float lastSeenTime = -999f;
    private bool caught;
    private float lastGuardSight = float.NegativeInfinity;
    private float lastCameraSight = float.NegativeInfinity;
    private float lastFloorSensor = float.NegativeInfinity;
    private float lastSprintHeard = float.NegativeInfinity;
    private const float CueHoldTime = 0.15f;

    public DetectionCue ActiveCue
    {
        get
        {
            float now = Time.time;
            if (now - lastGuardSight <= CueHoldTime) return DetectionCue.Guard;
            if (now - lastCameraSight <= CueHoldTime) return DetectionCue.Camera;
            if (now - lastFloorSensor <= CueHoldTime) return DetectionCue.FloorSensor;
            if (now - lastSprintHeard <= CueHoldTime) return DetectionCue.Sprint;
            return DetectionCue.None;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ReportDetection(float amount, DetectionCue cue)
    {
        if (caught) return;

        switch (cue)
        {
            case DetectionCue.Guard:
                lastGuardSight = Time.time;
                if (amount > 0f)
                    GameManager.Instance?.ReportGuardSight();
                break;
            case DetectionCue.Camera: lastCameraSight = Time.time; break;
            case DetectionCue.FloorSensor: lastFloorSensor = Time.time; break;
            case DetectionCue.Sprint: lastSprintHeard = Time.time; break;
        }

        AddSuspicion(amount);
    }

    public void AddSuspicion(float amount)
    {
        if (caught) return;
        lastSeenTime = Time.time;
        SetSuspicion(suspicion + amount);

        if (suspicion >= 100f)
        {
            caught = true;
            if (!GameManager.RequestCapture())
                Debug.Log("Player caught (no GameManager in this scene)");
        }
    }

    public void LockCapture()
    {
        caught = true;
        SetSuspicion(100f);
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
        GameManager.Instance?.RecordSuspicion(suspicion);
    }

    [ContextMenu("Test Add 30")]
    private void TestAdd() { AddSuspicion(30f); }
}
