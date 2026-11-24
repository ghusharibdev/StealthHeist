using UnityEngine;
using UnityEngine.Events;

public class SecurityCamera : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationAngle = 60f;   // total sweep
    public float rotationSpeed = 30f;   // degrees per second

    [Header("Vision")]
    public float viewDistance = 12f;
    public float viewAngle = 60f;
    public LayerMask obstacleMask;      // Environment only

    [Header("Detection")]
    public float detectionRate = 8f;    // suspicion per second
    public UnityEvent<float> OnPlayerDetected;

    [Header("State (read only)")]
    public bool canSeePlayer;

    private Quaternion baseRotation;
    private Transform player;
    private float nextFindTime;
    private float sweepTime;

    private void Awake()
    {
        baseRotation = transform.localRotation;
    }

    private void Update()
    {
        Sweep();
        FindPlayerIfNeeded();
        canSeePlayer = player != null && CanSeePlayer();

        if (canSeePlayer) ReportDetection(detectionRate * Time.deltaTime);
    }

    private void Sweep()
    {
        sweepTime += Time.deltaTime * rotationSpeed;
        float yaw = Mathf.PingPong(sweepTime, rotationAngle) - rotationAngle * 0.5f;
        transform.localRotation = baseRotation * Quaternion.Euler(0f, yaw, 0f);
    }

    private void FindPlayerIfNeeded()
    {
        if (player != null || Time.time < nextFindTime) return;
        nextFindTime = Time.time + 1f;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position;
        Vector3 target = player.position + Vector3.up * 1f;
        Vector3 toTarget = target - origin;
        float dist = toTarget.magnitude;
        if (dist > viewDistance || dist < 0.01f) return false;

        if (Vector3.Angle(transform.forward, toTarget) > viewAngle * 0.5f) return false;

        if (Physics.Raycast(origin, toTarget / dist, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            return false;

        return true;
    }

    private void ReportDetection(float amount)
    {
        if (OnPlayerDetected != null && OnPlayerDetected.GetPersistentEventCount() > 0)
        {
            OnPlayerDetected.Invoke(amount);
        }
        else if (DetectionManager.Instance != null)
        {
            DetectionManager.Instance.AddSuspicion(amount);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + left * viewDistance);
        Gizmos.DrawLine(transform.position, transform.position + right * viewDistance);
    }
}
