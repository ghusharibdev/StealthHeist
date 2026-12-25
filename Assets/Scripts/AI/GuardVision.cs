using UnityEngine;
using UnityEngine.Events;

public class GuardVision : MonoBehaviour
{
    [Header("Vision")]
    public float viewRadius = 15f;
    public float viewAngle = 60f;
    public float eyeHeight = 1.6f;
    public float crouchRadiusMultiplier = 0.6f;
    public float crouchAngleMultiplier = 0.8f;

    [Header("Masks")]
    public LayerMask playerMask;
    public LayerMask obstacleMask;

    [Header("Detection")]
    public float suspicionPerSecond = 25f;
    [SerializeField] private float sprintHearDistance = 6f;
    [SerializeField] private float hearingSuspicionPerSecond = 10f;
    [Header("Legacy - Ignored, Do Not Wire")]
    public UnityEvent<float> OnPlayerDetected;

    [Header("State (read only)")]
    public bool canSeePlayer;
    public bool CanHearPlayer { get; private set; }
    public Vector3 LastHeardPosition { get; private set; }
    public bool hasLastSeen;
    public Vector3 lastSeenPosition;
    public Transform seenPlayer;

    private Collider cachedCol;
    private PlayerController cachedPlayer;

    private readonly Collider[] hits = new Collider[8];

    private void Update()
    {
        canSeePlayer = false;
        CanHearPlayer = false;

        // The player is frozen while hacking the vault terminal, so guards ignore them until it closes.
        if (VaultBypassTerminal.IsHacking)
            return;

        float radius = Mathf.Max(viewRadius, sprintHearDistance);
        var candidates = playerMask.value == 0
            ? Physics.OverlapSphere(transform.position, radius, Physics.AllLayers, QueryTriggerInteraction.Ignore)
            : hits;
        int count = playerMask.value == 0 ? candidates.Length :
            Physics.OverlapSphereNonAlloc(transform.position, radius, candidates, playerMask,
                QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider col = candidates[i];
            if (!col.CompareTag("Player"))
                continue;

            bool crouching = IsCrouching(col);
            if (CanSee(col, crouching))
            {
                canSeePlayer = true;
                hasLastSeen = true;
                seenPlayer = col.transform;
                lastSeenPosition = col.transform.position;
                ReportDetection(suspicionPerSecond * Time.deltaTime);
                return;
            }

            if (!CanHearPlayer && !crouching && cachedPlayer != null && cachedPlayer.IsSprinting &&
                CanHear(col.transform.position))
            {
                CanHearPlayer = true;
                LastHeardPosition = col.transform.position;
            }
        }

        if (CanHearPlayer)
            DetectionManager.Instance?.ReportDetection(hearingSuspicionPerSecond * Time.deltaTime, DetectionCue.Sprint);
    }

    private bool CanSee(Collider col, bool crouching)
    {
        float radius = crouching ? viewRadius * crouchRadiusMultiplier : viewRadius;
        float angle = crouching ? viewAngle * crouchAngleMultiplier : viewAngle;
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Bounds body = col.bounds;
        Vector3 toTarget = body.center - eye;
        if (toTarget.sqrMagnitude > radius * radius)
            return false;

        Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);
        if (flat.sqrMagnitude > 0.0001f && Vector3.Angle(transform.forward, flat) > angle * 0.5f)
            return false;

        return HasSightline(eye, body.center) || (!crouching &&
            HasSightline(eye, new Vector3(body.center.x, body.max.y - 0.15f, body.center.z)));
    }

    private bool HasSightline(Vector3 eye, Vector3 target) =>
        !Physics.Linecast(eye, target, obstacleMask, QueryTriggerInteraction.Ignore);

    private bool CanHear(Vector3 target)
    {
        Vector3 ear = transform.position + Vector3.up * 0.85f;
        Vector3 footsteps = target + Vector3.up * 0.35f;
        float range = Physics.Linecast(ear, footsteps, obstacleMask, QueryTriggerInteraction.Ignore)
            ? sprintHearDistance * 0.55f : sprintHearDistance;
        return (target - transform.position).sqrMagnitude <= range * range;
    }

    private bool IsCrouching(Collider col)
    {
        if (col != cachedCol)
        {
            cachedCol = col;
            cachedPlayer = col.GetComponentInParent<PlayerController>();
        }
        return cachedPlayer != null && cachedPlayer.IsCrouching;
    }

    // Direct call. OnPlayerDetected is ignored on purpose.
    // Previous code used OnPlayerDetected if it had any entry, so one
    // Static 0 wiring in Inspector made it call AddSuspicion(0) forever.
    public void ReportDetection(float amount)
    {
        if (DetectionManager.Instance != null)
            DetectionManager.Instance.ReportDetection(amount, DetectionCue.Guard);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + left * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
    }
}