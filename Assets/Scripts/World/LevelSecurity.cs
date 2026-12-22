using UnityEngine;

// Applies the selected difficulty to this level's guards and cameras before patrols start.
// Normal keeps the scene exactly as authored. One per gameplay level (Main, Level2).
[DefaultExecutionOrder(-50)]
public class LevelSecurity : MonoBehaviour
{
    [System.Serializable]
    public struct Preset
    {
        public float guardViewRadius;
        public float guardViewAngle;
        public float guardSuspicionRate;
        public float cameraSweepSpeed;
        public float cameraDetectionRate;
    }

    [Header("Easy: 3 guards")]
    [Tooltip("The two guards switched off on Easy. Keep a guard on each required objective route.")]
    [SerializeField] private GameObject[] easyDisabledGuards;

    [Header("Hard: extra Gallery roving guard")]
    [Tooltip("An existing Gallery guard to copy, so the new one keeps its masks, animator and agent setup.")]
    [SerializeField] private GuardPatrol rovingGuardTemplate;
    [Tooltip("Parent whose children are the roving waypoints, e.g. a Gallery checkpoints group.")]
    [SerializeField] private Transform rovingRoute;
    [Tooltip("Walk the route backwards so the rover crosses the existing Gallery guard instead of trailing it.")]
    [SerializeField] private bool reverseRoute = true;

    [Header("Multipliers")]
    [SerializeField] private Preset easy = new()
    {
        guardViewRadius = 0.8f, guardViewAngle = 0.8f, guardSuspicionRate = 0.75f,
        cameraSweepSpeed = 0.7f, cameraDetectionRate = 0.7f
    };
    [SerializeField] private Preset hard = new()
    {
        guardViewRadius = 1.15f, guardViewAngle = 1.2f, guardSuspicionRate = 1.35f,
        cameraSweepSpeed = 1.35f, cameraDetectionRate = 1.35f
    };

    [Header("Testing")]
    [Tooltip("Editor only: force a preset when pressing Play on this scene directly.")]
    [SerializeField] private bool overrideInEditor;
    [SerializeField] private Difficulty editorDifficulty = Difficulty.Normal;

    public Difficulty Applied { get; private set; }

    private void Awake()
    {
        // A direct level start has no GameManager yet (it is created after scene load), so it plays Normal.
        Applied = GameManager.Instance != null ? GameManager.Instance.SelectedDifficulty : Difficulty.Normal;
#if UNITY_EDITOR
        if (overrideInEditor)
            Applied = editorDifficulty;
#endif

        if (Applied == Difficulty.Easy)
        {
            foreach (var guard in easyDisabledGuards)
                if (guard != null)
                    guard.SetActive(false);
            Scale(easy);
        }
        else if (Applied == Difficulty.Hard)
        {
            SpawnRovingGuard();
            Scale(hard);
        }

        Debug.Log($"[LevelSecurity] {gameObject.scene.name}: {Applied} preset applied.");
    }

    private void SpawnRovingGuard()
    {
        if (rovingGuardTemplate == null || rovingRoute == null || rovingRoute.childCount == 0)
        {
            Debug.LogWarning("[LevelSecurity] Hard roving guard skipped: assign a template guard and a route.");
            return;
        }

        int count = rovingRoute.childCount;
        var route = new Transform[count];
        for (int i = 0; i < count; i++)
            route[i] = rovingRoute.GetChild(reverseRoute ? count - 1 - i : i);

        var rover = Instantiate(rovingGuardTemplate, route[0].position, rovingGuardTemplate.transform.rotation,
            rovingGuardTemplate.transform.parent);
        rover.name = "Gallery Roving Guard";
        rover.waypoints = route;
    }

    // Runs after any spawn, so the rover gets the same multipliers as everyone else.
    private static void Scale(Preset p)
    {
        foreach (var vision in FindObjectsByType<GuardVision>())
        {
            vision.viewRadius *= p.guardViewRadius;
            vision.viewAngle *= p.guardViewAngle;
            vision.suspicionPerSecond *= p.guardSuspicionRate;
        }

        foreach (var cam in FindObjectsByType<SecurityCamera>())
        {
            cam.rotationSpeed *= p.cameraSweepSpeed;
            cam.detectionRate *= p.cameraDetectionRate;
        }
    }
}
