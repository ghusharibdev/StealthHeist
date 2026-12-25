using UnityEngine;
using UnityEngine.SceneManagement;

// One source on the persistent GameManager, shared by both gameplay levels.
// Uses the existing Pause/Mute controls; no mixer or per-scene wiring is needed.
[DisallowMultipleComponent]
public sealed class GameplayMusic : MonoBehaviour
{
    [SerializeField] private AudioClip track;
    [SerializeField, Range(0f, 1f)] private float volume = 0.09f;
    [SerializeField, Range(0f, 1f)] private float alarmMultiplier = 0.35f;
    private AudioSource source;
    private bool suspended;
    private bool background;
    private bool focused = true;
    private bool alarmActive;

    private void Awake()
    {
        if (track == null)
            track = Resources.Load<AudioClip>("Audio/HeistLoop");
        source = gameObject.AddComponent<AudioSource>();
        source.clip = track;
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.priority = 200; // Gameplay effects have priority over this bed.
        source.volume = 0f;
        if (track == null)
            Debug.LogWarning("Gameplay music: import an audio clip named HeistLoop into Assets/Resources/Audio. See HADIA_MUSIC_AND_RESULTS.md.", this);
    }

    private void Update()
    {
        var manager = GameManager.Instance;
        bool gameplay = GameManager.IsGameplayLevel(SceneManager.GetActiveScene().name);
        if (!gameplay || (manager != null && manager.isMissionOver) || source.clip == null)
        {
            source.Stop();
            source.volume = 0f;
            suspended = false;
            alarmActive = false;
            return;
        }

        bool pause = background || !focused || Time.timeScale <= 0f || (manager != null && manager.isGamePaused);
        if (pause)
        {
            if (!suspended)
                source.Pause();
            suspended = true;
            return;
        }
        if (suspended)
        {
            source.UnPause();
            suspended = false;
        }
        if (!source.isPlaying)
            source.Play();

        float suspicion = DetectionManager.Instance != null ? DetectionManager.Instance.suspicion : 0f;
        if (suspicion >= DetectionManager.AlarmThreshold)
            alarmActive = true;
        else if (suspicion < 20f)
            alarmActive = false;
        float target = volume * (alarmActive ? alarmMultiplier : 1f);
        source.volume = Mathf.MoveTowards(source.volume, target, Time.unscaledDeltaTime * 0.12f);
    }

    private void OnApplicationPause(bool paused) => background = paused;
    private void OnApplicationFocus(bool hasFocus) => focused = hasFocus;
    private void OnDisable()
    {
        if (source != null)
        {
            source.Stop();
            source.volume = 0f;
        }
        suspended = false;
        alarmActive = false;
    }
}
