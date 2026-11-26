using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Pickup : MonoBehaviour
{
    [SerializeField] private string objectiveId;
    [SerializeField] private Transform display;
    [SerializeField] private float rotationSpeed = 45f;

    public string ObjectiveId => objectiveId;

    private void Update() => display.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Time.timeScale > 0f &&
            ObjectiveManager.Instance != null && ObjectiveManager.Instance.TryCollect(objectiveId))
            gameObject.SetActive(false);
    }
}
