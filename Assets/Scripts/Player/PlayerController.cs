using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float crouchSpeed = 1.5f;
    public float sprintSpeed = 5f;
    public float turnSpeed = 10f;
    public float gravity = -19.62f;
    public Transform cameraTransform;
    [SerializeField] private CameraHeading cameraHeading;
    public bool isCrouching;
    [SerializeField] private float jumpHeight = 0.75f;
    [SerializeField] private float crouchHeight = 1.1f;
    [SerializeField] private LayerMask postureObstacles = Physics.DefaultRaycastLayers;

    public bool IsCrouching => isCrouching;
    public bool IsSprinting { get; private set; }

    private CharacterController controller;
    private PlayerHealth health;
    private float verticalVelocity;
    private float standHeight;
    private Vector3 standCenter;
    private bool crouchRequested;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<PlayerHealth>();
        standHeight = controller.height;
        standCenter = controller.center;
        crouchRequested = isCrouching;
        // Apply the capsule dimensions even if the prefab starts crouched.
        isCrouching = false;
        SetCrouch(crouchRequested);
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        bool canControl = (health == null || !health.isCaught) &&
            (GameManager.Instance == null || !GameManager.Instance.isMissionOver);
        bool touch = MobileInput.UseTouch;
        Vector2 input = Vector2.zero;
        if (canControl)
        {
            input = touch ? new Vector2(MobileInput.Horizontal, MobileInput.Vertical)
                : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (!touch && (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl) ||
                Input.GetKeyDown(KeyCode.RightControl)))
                crouchRequested = !crouchRequested;
            SetCrouch(touch ? MobileInput.CrouchHeld : crouchRequested);
        }

        var forward = cameraHeading != null
            ? cameraHeading.GetMovementForward(input.sqrMagnitude > 0.001f)
            : cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        forward.y = 0f;
        forward.Normalize();
        var right = Vector3.Cross(Vector3.up, forward);
        var direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

        bool sprint = canControl && (touch ? MobileInput.SprintHeld : Input.GetKey(KeyCode.LeftShift));
        bool jump = !touch && canControl && Input.GetKeyDown(KeyCode.Space);
        Move(direction, sprint, jump);
    }

    private void Move(Vector3 direction, bool sprint, bool jump)
    {
        bool moving = direction.sqrMagnitude > 0.001f;
        bool canSprint = sprint && moving && !isCrouching && controller.isGrounded;
        if (moving)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction),
                turnSpeed * Time.deltaTime);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        if (controller.isGrounded && !isCrouching && jump)
            verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);

        verticalVelocity += gravity * Time.deltaTime;
        float speed = isCrouching ? crouchSpeed : canSprint ? sprintSpeed : walkSpeed;
        controller.Move((direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;
        IsSprinting = canSprint && horizontalVelocity.sqrMagnitude > 0.01f;
    }

    private void OnDisable()
    {
        IsSprinting = false;
        cameraHeading?.ResetMovementHeading();
    }

    private void SetCrouch(bool requested)
    {
        if (requested == isCrouching)
            return;

        if (!requested)
        {
            float radius = Mathf.Max(0.05f, controller.radius - controller.skinWidth);
            // Check the space added above the crouched capsule, ignoring our own colliders.
            // A head-only sphere misses low beams between crouching and standing height.
            float bottom = standCenter.y - standHeight * 0.5f;
            Vector3 lower = transform.TransformPoint(new Vector3(standCenter.x,
                bottom + controller.height - radius, standCenter.z));
            Vector3 upper = transform.TransformPoint(standCenter + Vector3.up * (standHeight * 0.5f - radius));
            foreach (Collider obstacle in Physics.OverlapCapsule(lower, upper, radius,
                postureObstacles, QueryTriggerInteraction.Ignore))
            {
                if (obstacle != controller && !obstacle.transform.IsChildOf(transform))
                    return;
            }
        }

        isCrouching = requested;
        float height = isCrouching ? crouchHeight : standHeight;
        controller.height = height;
        controller.center = standCenter + Vector3.down * ((standHeight - height) * 0.5f);
    }
}
