using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    public float speedDampTime = 0.1f;

    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int IsCrouching = Animator.StringToHash("IsCrouching");
    private static readonly int IsSprinting = Animator.StringToHash("IsSprinting");

    private CharacterController controller;
    private Animator animator;
    private PlayerController player;
    private bool surrendering;
    private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
    private static readonly int SurrenderState = Animator.StringToHash("Base Layer.Surrender");

    public float CaptureDuration { get; private set; } = 1.75f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (surrendering) return;

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        animator.SetFloat(Speed, velocity.magnitude, speedDampTime, Time.deltaTime);
        animator.SetBool(IsCrouching, player != null && player.IsCrouching);
        animator.SetBool(IsSprinting, player != null && player.IsSprinting);
    }
    public void Surrender(Transform captor)
    {
        if (surrendering) return;

        surrendering = true;
        if (captor != null)
        {
            var direction = captor.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
        }

        animator.SetFloat(Speed, 0f);
        animator.SetBool(IsCrouching, false);
        animator.SetBool(IsSprinting, false);
        animator.applyRootMotion = false;
        if (animator.isHuman && animator.HasState(0, SurrenderState))
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == "Surrender")
                    CaptureDuration = Mathf.Max(CaptureDuration, clip.length + 0.35f);
            animator.CrossFadeInFixedTime(SurrenderState, 0.2f, 0, 0f);
            return;
        }

        Debug.LogWarning("Surrender animation is missing; using standing idle for capture.", this);
        if (animator.HasState(0, Idle))
            animator.CrossFadeInFixedTime(Idle, 0.16f, 0);
    }
}
