using UnityEngine;

public class CoinDistraction : MonoBehaviour
{
    [SerializeField] private AudioClip impact;
    [SerializeField] private float hearRadius = 6f;
    private Vector3 start;
    private Vector3 landing;
    private float elapsed;
    private bool flying;
    private const float FlightTime = 0.45f;

    public void Launch(Vector3 origin, Vector3 destination)
    {
        start = origin;
        landing = destination;
        elapsed = 0f;
        flying = true;
    }

    private void Update()
    {
        if (!flying)
            return;

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / FlightTime);
        transform.position = Vector3.Lerp(start, landing, progress) +
            Vector3.up * (Mathf.Sin(progress * Mathf.PI) * 0.65f);
        transform.Rotate(0f, 300f * Time.deltaTime, 450f * Time.deltaTime);
        if (progress < 1f)
            return;

        flying = false;
        transform.rotation = Quaternion.identity;
        foreach (var guard in FindObjectsByType<GuardFSM>())
        {
            if ((guard.transform.position - landing).sqrMagnitude <= hearRadius * hearRadius)
                guard.InvestigateNoise(landing);
        }

        if (impact != null)
            AudioSource.PlayClipAtPoint(impact, landing, 0.6f);
        Destroy(gameObject, 3f);
    }
}
