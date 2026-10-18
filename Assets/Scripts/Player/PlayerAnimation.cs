using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    public float speedDampTime = 0.1f;

    private CharacterController controller;
    private Animator animator;
    private PlayerController player;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        // Horizontal speed only (ignore falling/gravity)
        Vector3 v = controller.velocity;
        v.y = 0f;
        float speed = v.magnitude;

        animator.SetFloat("Speed", speed, speedDampTime, Time.deltaTime);

        bool crouching = player != null && player.isCrouching;
        animator.SetBool("IsCrouching", crouching);
    }
}