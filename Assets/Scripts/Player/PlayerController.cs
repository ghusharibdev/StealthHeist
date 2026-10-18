using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Speeds")]
    public float walkSpeed = 3f;
    public float crouchSpeed = 1.5f;
    public float turnSpeed = 10f;

    [Header("Physics")]
    public float gravity = -20f;

    [Header("State")]
    public bool isCrouching;

    [Header("References")]
    public Transform cameraTransform;

    private CharacterController controller;
    private PlayerHealth health; // NEW
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<PlayerHealth>(); // NEW
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // NEW: when caught, ignore input but keep gravity running
        bool caught = health != null && health.isCaught;

        Vector2 input = caught ? Vector2.zero : ReadMoveInput();
        if (!caught) HandleCrouch();
        Move(input);
    }

    // All input lives here, so it is easy to change later.
    Vector2 ReadMoveInput()
    {
        return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
            isCrouching = !isCrouching;
    }

    void Move(Vector2 input)
    {
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
        }

        Vector3 direction = forward * input.y + right * input.x;
        if (direction.magnitude > 1f) direction.Normalize();

        float speed = isCrouching ? crouchSpeed : walkSpeed;
        Vector3 horizontalMove = direction * speed;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = horizontalMove + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}