using UnityEngine;

public class MuseumAlarm : MonoBehaviour
{
    [SerializeField] private Renderer beacon;
    [SerializeField] private Light alarmLight;
    [Tooltip("Legacy looping siren: muted; short spotting/capture cues now come from GameManager.")]
    [SerializeField] private AudioSource siren;
    [SerializeField] private ParticleSystem sparks;
    [SerializeField] private Color glow = new(1f, 0.09f, 0.025f);
    private static readonly int ColorProperty = Shader.PropertyToID("_BaseColor");
    private MaterialPropertyBlock properties;
    private bool activeAlarm;
    private bool emittedSparks;

    private void Awake()
    {
        properties = new MaterialPropertyBlock();
        if (siren != null)
        {
            siren.Stop();
            siren.playOnAwake = false;
            siren.enabled = false;
        }
    }

    private void Update()
    {
        float suspicion = DetectionManager.Instance != null ? DetectionManager.Instance.suspicion : 0f;
        if (!activeAlarm && suspicion >= DetectionManager.AlarmThreshold)
        {
            activeAlarm = true;
        }
        else if (activeAlarm && suspicion < 20f)
        {
            activeAlarm = false;
        }

        float pulse = activeAlarm ? 1.4f + 1.8f * Mathf.PingPong(Time.time * 1.45f, 1f) : 0.2f;
        if (beacon != null)
        {
            properties.SetColor(ColorProperty, glow * pulse);
            beacon.SetPropertyBlock(properties);
        }
        if (alarmLight != null)
            alarmLight.intensity = activeAlarm ? pulse : 0f;
        if (!emittedSparks && suspicion >= 100f)
        {
            emittedSparks = true;
            if (sparks != null)
                sparks.Emit(24);
        }
    }
}
