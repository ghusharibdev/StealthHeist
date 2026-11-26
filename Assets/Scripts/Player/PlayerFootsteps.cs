using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip step;
    [SerializeField] private ParticleSystem puff;
    private CharacterController controller;
    private PlayerController player;
    private AudioSource source;
    private float nextStep;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        player = GetComponent<PlayerController>();
        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Vector3 speed = controller.velocity;
        speed.y = 0f;
        if (Time.timeScale == 0f || !controller.isGrounded || speed.sqrMagnitude < 0.2f || Time.time < nextStep)
            return;

        bool crouching = player.IsCrouching;
        nextStep = Time.time + (crouching ? 0.9f : player.IsSprinting ? 0.32f : 0.5f);
        if (step != null)
            source.PlayOneShot(step, crouching ? 0.3f : 0.5f);
        if (!crouching && puff != null)
            puff.Emit(5);
    }
}
