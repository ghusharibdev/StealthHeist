using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class VaultFloorSensor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float suspicionPerSecond = 14f;
    [SerializeField, Min(0f)] private float healthDamagePerSecond = 10f;

    private Collider cachedCollider;
    private PlayerHealth cachedHealth;

    private void OnTriggerStay(Collider other)
    {
        // Unity sends trigger callbacks to disabled components too, so a bypassed (disabled) sensor must check this.
        if (!isActiveAndEnabled || !other.CompareTag("Player"))
            return;

        DetectionManager.Instance?.ReportDetection(suspicionPerSecond * Time.fixedDeltaTime, DetectionCue.FloorSensor);

        if (other != cachedCollider)
        {
            cachedCollider = other;
            cachedHealth = other.GetComponentInParent<PlayerHealth>();
        }
        // Zero health raises PlayerHealth.OnPlayerCaught, which the levels already wire to capture.
        if (cachedHealth != null)
            cachedHealth.TakeDamage(healthDamagePerSecond * Time.fixedDeltaTime);
    }
}
