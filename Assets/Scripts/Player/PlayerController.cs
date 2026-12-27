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

    private const float MaxMoveDeltaTime = 0.05f;
    private const float TerminalFallSpeed = -20f;
    private const float VoidRecoveryDrop = 4f;

    private CharacterController controller;
    private PlayerHealth health;
    private float verticalVelocity;
    private float standHeight;
    private Vector3 standCenter;
    private bool crouchRequested;
    private Vector3 spawnPosition;
    private Vector3 lastSafePosition;
    private bool settledOnFloor;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<PlayerHealth>();
        // Keep the capsule's collision skin at or above local Y = 0 so Eve does not spawn
        // already penetrating zero-thickness ProBuilder floor MeshColliders.
        float minCenterY = controller.height * 0.5f + controller.skinWidth;
        if (controller.center.y < minCenterY)
            controller.center = new Vector3(controller.center.x, minCenterY, controller.center.z);

        standHeight = controller.height;
        standCenter = controller.center;
        crouchRequested = isCrouching;
        // Apply the capsule dimensions even if the prefab starts crouched.
        isCrouching = false;
        SetCrouch(crouchRequested);
        spawnPosition = transform.position;
        lastSafePosition = spawnPosition;
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        SnapAboveFloor();
        spawnPosition = transform.position;
        lastSafePosition = spawnPosition;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        float dt = Mathf.Min(Time.deltaTime, MaxMoveDeltaTime);
        if (dt <= 0f)
            return;

        bool canControl = (health == null || !health.isCaught) &&
            (GameManager.Instance == null || !GameManager.Instance.isMissionOver);
        bool touch = MobileInput.UseTouch;
        Vector2 input = Vector2.zero;
        if (canControl)
        {
            input = touch ? new Vector2(MobileInput.Horizontal, MobileInput.Vertical)
                : GameplayInput.Movement;
            if (!touch && GameplayInput.CrouchPressed)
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

        bool sprint = canControl && (touch ? MobileInput.SprintHeld : GameplayInput.SprintHeld);
        bool jump = !touch && canControl && GameplayInput.JumpPressed;
        Move(direction, sprint, jump, dt);
    }

    private void Move(Vector3 direction, bool sprint, bool jump, float dt)
    {
        bool moving = direction.sqrMagnitude > 0.001f;
        bool canSprint = sprint && moving && !isCrouching && controller.isGrounded;
        if (moving)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction),
                turnSpeed * dt);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        if (controller.isGrounded && !isCrouching && jump)
            verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);

        if (!settledOnFloor && !controller.isGrounded)
            verticalVelocity = -1f;
        else
            verticalVelocity = Mathf.Max(verticalVelocity + gravity * dt, TerminalFallSpeed);

        float speed = isCrouching ? crouchSpeed : canSprint ? sprintSpeed : walkSpeed;
        controller.Move((direction * speed + Vector3.up * verticalVelocity) * dt);

        if (controller.isGrounded)
        {
            settledOnFloor = true;
            if (transform.position.y >= spawnPosition.y - 2f)
                lastSafePosition = transform.position;
        }
        else if (transform.position.y < spawnPosition.y - VoidRecoveryDrop)
        {
            RecoverToSafePosition();
        }

        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;
        IsSprinting = canSprint && horizontalVelocity.sqrMagnitude > 0.01f;
    }

    private void SnapAboveFloor()
    {
        Vector3 probeOrigin = transform.position + Vector3.up * 0.5f;
        if (TryFindGround(probeOrigin, 1.5f, out float groundY))
        {
            float targetY = groundY + 0.02f;
            if (transform.position.y < targetY)
                WarpTo(new Vector3(transform.position.x, targetY, transform.position.z));
        }
        else
        {
            Physics.SyncTransforms();
        }
    }

    private bool TryFindGround(Vector3 origin, float maxDistance, out float groundY)
    {
        groundY = 0f;
        RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, maxDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float bestDistance = float.PositiveInfinity;
        bool found = false;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == controller || hit.collider.transform.IsChildOf(transform))
                continue;
            if (hit.distance < bestDistance)
            {
                bestDistance = hit.distance;
                groundY = hit.point.y;
                found = true;
            }
        }
        return found;
    }

    private void RecoverToSafePosition()
    {
        Vector3 target = lastSafePosition + Vector3.up * 0.1f;
        if (TryFindGround(lastSafePosition + Vector3.up * 1f, 3f, out float groundY))
            target.y = Mathf.Max(target.y, groundY + 0.05f);
        WarpTo(target);
        verticalVelocity = 0f;
        settledOnFloor = false;
        Debug.LogWarning("Player fell below floor bounds and was recovered to the last safe position.", this);
    }

    private void WarpTo(Vector3 position)
    {
        bool wasEnabled = controller.enabled;
        controller.enabled = false;
        transform.position = position;
        controller.enabled = wasEnabled;
        Physics.SyncTransforms();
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
