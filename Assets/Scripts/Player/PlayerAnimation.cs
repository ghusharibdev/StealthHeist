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
    private Transform head;
    private bool surrendering;
    private float surrenderStarted;
    private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerController>();
        if (animator.isHuman) head = animator.GetBoneTransform(HumanBodyBones.Head);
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
        surrenderStarted = Time.unscaledTime;
        if (captor != null)
        {
            var direction = captor.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
        }

        animator.SetFloat(Speed, 0f);
        animator.SetBool(IsCrouching, false);
        animator.SetBool(IsSprinting, false);
        if (animator.HasState(0, Idle))
            animator.CrossFadeInFixedTime(Idle, 0.16f, 0);
    }

    private void OnAnimatorIK(int layer)
    {
        if (!surrendering || layer != 0 || head == null)
            return;

        float t = Mathf.Clamp01((Time.unscaledTime - surrenderStarted) / 0.32f);
        float weight = Mathf.SmoothStep(0f, 1f, t);
        RaiseHand(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, -1f, weight);
        RaiseHand(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, 1f, weight);
    }

    private void RaiseHand(AvatarIKGoal hand, AvatarIKHint elbow, float side, float weight)
    {
        Vector3 center = head.position;
        Vector3 lateral = transform.right * side;
        Vector3 forward = transform.forward;
        animator.SetIKPositionWeight(hand, weight);
        animator.SetIKPosition(hand, center + lateral * 0.38f + Vector3.up * 0.15f + forward * 0.15f);
        animator.SetIKHintPositionWeight(elbow, weight);
        animator.SetIKHintPosition(elbow, center + lateral * 0.50f - Vector3.up * 0.30f - forward * 0.06f);
    }
}
