using UnityEngine;
using UnityEngine.Audio;

// Physical distraction coin. Launched with AddForce, bounces on its Physics Material,
// and makes one noise on its first impact even if it keeps bouncing.
[RequireComponent(typeof(Rigidbody))]
public class CoinDistraction : MonoBehaviour
{
    [SerializeField] private AudioClip impact;
    [Tooltip("Hadia's Audio Mixer SFX group. Leave empty until the mixer exists.")]
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField, Min(0.1f)] private float hearRadius = 10f;
    [Tooltip("Seconds a guard searches the impact area after reaching it.")]
    [SerializeField, Min(0f)] private float inspectDuration = 10f;
    [SerializeField] private float flightTime = 0.5f;
    [SerializeField] private float lifetime = 4f;

    private Rigidbody body;
    private bool resolved;

    private void Awake() => body = GetComponent<Rigidbody>();

    // Solve the launch velocity for a ballistic arc that lands at destination after flightTime.
    public void Launch(Vector3 origin, Vector3 destination, Collider[] ignore)
    {
        foreach (var other in ignore)
            foreach (var mine in GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(mine, other);

        Vector3 velocity = (destination - origin) / flightTime - 0.5f * Physics.gravity * flightTime;
        body.AddForce(velocity, ForceMode.VelocityChange);
        body.AddTorque(Random.onUnitSphere * 10f, ForceMode.VelocityChange);
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (resolved)
            return;
        resolved = true;

        Vector3 point = collision.GetContact(0).point;
        foreach (var guard in FindObjectsByType<GuardFSM>())
        {
            if ((guard.transform.position - point).sqrMagnitude <= hearRadius * hearRadius)
                guard.InvestigateNoise(point, inspectDuration);
        }

        if (impact == null)
            return;
        var source = gameObject.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = sfxGroup;
        source.spatialBlend = 1f;
        source.minDistance = 1f;
        source.maxDistance = 20f;
        source.PlayOneShot(impact, 0.6f);
    }
}
