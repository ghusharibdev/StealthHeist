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

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        animator.SetFloat(Speed, velocity.magnitude, speedDampTime, Time.deltaTime);
        animator.SetBool(IsCrouching, player != null && player.IsCrouching);
        animator.SetBool(IsSprinting, player != null && player.IsSprinting);
    }
}
