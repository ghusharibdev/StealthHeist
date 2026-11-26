using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class VaultFloorSensor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float suspicionPerSecond = 14f;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
            DetectionManager.Instance?.ReportDetection(suspicionPerSecond * Time.fixedDeltaTime, DetectionCue.FloorSensor);
    }
}
