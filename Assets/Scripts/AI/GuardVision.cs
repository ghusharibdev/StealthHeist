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

    private void Update()
    {
        canSeePlayer = false;
        CanHearPlayer = false;

        int mask = playerMask.value == 0 ? Physics.AllLayers : playerMask.value;
        Collider[] hits = Physics.OverlapSphere(transform.position, viewRadius, mask);

        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i];
            if (!col.CompareTag("Player")) continue;
            if (!CanSee(col))
            {
                if (cachedPlayer != null && cachedPlayer.IsSprinting && !cachedPlayer.IsCrouching &&
                    (col.transform.position - transform.position).sqrMagnitude <= sprintHearDistance * sprintHearDistance)
                {
                    CanHearPlayer = true;
                    LastHeardPosition = col.transform.position;
                    DetectionManager.Instance?.ReportDetection(hearingSuspicionPerSecond * Time.deltaTime, DetectionCue.Sprint);
                }
                continue;
            }

            canSeePlayer = true;
            hasLastSeen = true;
            seenPlayer = col.transform;
            lastSeenPosition = col.transform.position;
            ReportDetection(suspicionPerSecond * Time.deltaTime);
            break;
        }
    }

    private bool CanSee(Collider col)
    {
        bool crouching = IsCrouching(col);
        float radius = crouching ? viewRadius * crouchRadiusMultiplier : viewRadius;
        float angle = crouching ? viewAngle * crouchAngleMultiplier : viewAngle;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 toTarget = col.bounds.center - eye;
        float dist = toTarget.magnitude;
        if (dist < 0.01f) return true;
        if (dist > radius) return false;

        Vector3 flat = toTarget;
        flat.y = 0f;
        if (flat.sqrMagnitude > 0.0001f && Vector3.Angle(transform.forward, flat) > angle * 0.5f)
            return false;

        if (Physics.Raycast(eye, toTarget / dist, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            return false;

        return true;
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