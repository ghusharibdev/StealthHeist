using UnityEngine;
using UnityEngine.SceneManagement;

// Short player feedback on the persistent GameManager, shared by both levels.
[DisallowMultipleComponent]
public sealed class GameplayFeedback : MonoBehaviour
{
    private AudioSource alertSource;
    private AudioSource pickupSource;
    private AudioClip spotted;
    private AudioClip captured;
    private AudioClip objective;
    private float lastGuardSight = float.NegativeInfinity;
    private float nextWarning;
    private bool capturePlayed;

    private void Awake()
    {
        spotted = Resources.Load<AudioClip>("Feedback/GuardSpotted");
        captured = Resources.Load<AudioClip>("Feedback/PlayerCaught");
        objective = Resources.Load<AudioClip>("Feedback/ObjectiveCollected");
        alertSource = CreateSource(32);
        pickupSource = CreateSource(64);
        if (spotted == null || captured == null || objective == null)
            Debug.LogWarning("One or more gameplay feedback clips are missing from Resources/Feedback.", this);
    }

    private AudioSource CreateSource(int priority)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.priority = priority;
        return source;
    }

    private bool CanPlay => isActiveAndEnabled && Time.timeScale > 0f &&
        GameManager.IsGameplayLevel(SceneManager.GetActiveScene().name) &&
        (GameManager.Instance == null || !GameManager.Instance.isGamePaused);

    public void ResetForAttempt()
    {
        lastGuardSight = float.NegativeInfinity;
        nextWarning = 0f;
        capturePlayed = false;
        alertSource.Stop();
        pickupSource.Stop();
    }

    public void ReportGuardSight()
    {
        if (!CanPlay || capturePlayed || (GameManager.Instance != null && GameManager.Instance.isMissionOver))
            return;
        float now = Time.time;
        // All guards report here: continuous sight and multiple guards share one cue.
        // Brief occlusion does not retrigger it. A fresh sighting needs a 1.5s gap
        // and at least 3s since the preceding warning.
        bool fresh = now - lastGuardSight >= 1.5f;
        lastGuardSight = now;
        if (!fresh || now < nextWarning)
            return;
        nextWarning = now + 3f;
        Play(alertSource, spotted, 0.22f);
    }

    public void PlayCaught()
    {
        if (!CanPlay || capturePlayed)
            return;
        capturePlayed = true;
        alertSource.Stop();
        pickupSource.Stop();
        Play(alertSource, captured, 0.30f);
    }

    public void PlayObjective()
    {
        if (!CanPlay || capturePlayed || (GameManager.Instance != null && GameManager.Instance.isMissionOver))
            return;
        Play(pickupSource, objective, 0.26f);
    }

    private static void Play(AudioSource source, AudioClip clip, float volume)
    {
        if (clip == null) return;
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    private void OnDisable()
    {
        if (alertSource != null) alertSource.Stop();
        if (pickupSource != null) pickupSource.Stop();
    }
}
