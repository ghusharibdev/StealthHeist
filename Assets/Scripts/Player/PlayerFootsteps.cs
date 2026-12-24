using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(AudioSource), typeof(PlayerController))]
public class PlayerFootsteps : MonoBehaviour
{
    [Tooltip("Fallback for older scene instances. Assign Steps for varied footsteps.")]
    [SerializeField] private AudioClip step;
    [SerializeField] private AudioClip[] steps;
    [SerializeField] private ParticleSystem puff;

    [Header("Distance between footsteps (metres)")]
    [SerializeField, Min(0.1f)] private float walkStepDistance = 1.5f;
    [SerializeField, Min(0.1f)] private float sprintStepDistance = 1.6f;
    [SerializeField, Min(0.1f)] private float crouchStepDistance = 1.35f;
    [SerializeField, Min(0.01f)] private float minimumSpeed = 0.15f;

    [Header("Sound levels")]
    [SerializeField, Range(0f, 1f)] private float walkVolume = 0.22f;
    [SerializeField, Range(0f, 1f)] private float sprintVolume = 0.32f;
    [SerializeField, Range(0f, 1f)] private float crouchVolume = 0.07f;
    [SerializeField, Range(0f, 0.2f)] private float pitchVariation = 0.04f;

    private CharacterController controller;
    private PlayerController player;
    private PlayerHealth health;
    private AudioSource source;
    private AudioClip lastStep;
    private float stepProgress = 0.5f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        player = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.dopplerLevel = 0f;
    }

    private void Update()
    {
        Vector3 speed = controller.velocity;
        speed.y = 0f;
        if (Time.timeScale == 0f || !controller.isGrounded || speed.sqrMagnitude < minimumSpeed * minimumSpeed ||
            (health != null && health.isCaught) ||
            (GameManager.Instance != null && GameManager.Instance.isMissionOver))
        {
            ResetFootsteps();
            return;
        }

        bool crouching = player.IsCrouching;
        bool sprinting = player.IsSprinting;
        float stride = crouching ? crouchStepDistance : sprinting ? sprintStepDistance : walkStepDistance;
        stepProgress += speed.magnitude * Time.deltaTime / Mathf.Max(0.1f, stride);
        if (stepProgress < 1f)
            return;

        // Emit at most once per frame, even after a long frame on a phone.
        stepProgress %= 1f;
        AudioClip clip = NextStep();
        if (clip != null)
        {
            float volume = crouching ? crouchVolume : sprinting ? sprintVolume : walkVolume;
            source.pitch = Random.Range(1f - pitchVariation, 1f + pitchVariation);
            source.PlayOneShot(clip, volume * Random.Range(0.92f, 1f));
            lastStep = clip;
        }
        if (!crouching && puff != null)
            puff.Emit(5);
    }

    private AudioClip NextStep()
    {
        int alternatives = 0;
        if (steps != null)
        {
            foreach (AudioClip clip in steps)
                if (clip != null && clip != lastStep)
                    alternatives++;

            if (alternatives > 0)
            {
                int selected = Random.Range(0, alternatives);
                foreach (AudioClip clip in steps)
                    if (clip != null && clip != lastStep && selected-- == 0)
                        return clip;
            }

            // A single assigned clip is still usable; empty slots are ignored.
            foreach (AudioClip clip in steps)
                if (clip != null)
                    return clip;
        }
        return step;
    }

    private void OnDisable() => ResetFootsteps();

    private void ResetFootsteps()
    {
        stepProgress = 0.5f;
        if (source != null && source.isPlaying)
            source.Stop();
    }
}
