using UnityEngine;

public class CoinThrow : MonoBehaviour
{
    [SerializeField] private CoinDistraction coinPrefab;
    [SerializeField] private LayerMask obstacles;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float cooldown = 1.5f;
    private float readyAt;

    private void Update()
    {
        bool requested = MobileInput.ConsumeThrow() || Input.GetKeyDown(KeyCode.Q);
        if (requested && Time.timeScale > 0f &&
            (GameManager.Instance == null || !GameManager.Instance.isMissionOver))
            Throw();
    }

    public void Throw()
    {
        if (coinPrefab == null || Time.time < readyAt)
            return;

        readyAt = Time.time + cooldown;
        Vector3 origin = transform.position + Vector3.up * 1.1f;
        float availableDistance = distance;
        if (Physics.Raycast(origin, transform.forward, out RaycastHit wall, distance, obstacles,
                QueryTriggerInteraction.Ignore))
            availableDistance = Mathf.Max(0f, wall.distance - 0.45f);

        Vector3 destination = origin + transform.forward * availableDistance;
        if (Physics.Raycast(destination + Vector3.up, Vector3.down, out RaycastHit floor, 4f, obstacles,
                QueryTriggerInteraction.Ignore))
            destination = floor.point + Vector3.up * 0.06f;

        Instantiate(coinPrefab, origin, Quaternion.identity)
            .Launch(origin, destination, GetComponentsInChildren<Collider>());
    }
}
