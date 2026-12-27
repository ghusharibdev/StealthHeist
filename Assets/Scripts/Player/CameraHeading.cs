using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraHeading : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField, Min(0.01f)] private float turnSmoothTime = 0.4f;
    [SerializeField, Min(1f)] private float maxTurnSpeed = 120f;
    [SerializeField, Min(0f)] private float orbitReturnDelay = 0.6f;
    [SerializeField, Min(0f)] private float stopRecenterDelay = 0.5f;

    public bool IsManualOrbit { get; private set; }

    private CharacterController playerBody;
    private float turnVelocity;
    private float lastManualOrbit = float.NegativeInfinity;
    private float lastMovingTime = float.NegativeInfinity;
    private bool movementInputActive;
    private bool recenterRequested;

    private void Awake()
    {
        if (player == null)
            return;

        playerBody = player.GetComponent<CharacterController>();
        transform.SetPositionAndRotation(player.position, Quaternion.Euler(0f, player.eulerAngles.y, 0f));
    }

    private void Update()
    {
        float yaw = MobileInput.ConsumeLook();
        IsManualOrbit = false;
        if (Time.timeScale == 0f)
            return;

        IsManualOrbit = MobileInput.UseTouch
            ? MobileInput.LookHeld || Mathf.Abs(yaw) > 0.0001f
            : GameplayInput.OrbitHeld;
        if (!MobileInput.UseTouch && IsManualOrbit)
            yaw += GameplayInput.OrbitDelta * mouseSensitivity;

        if (IsManualOrbit)
        {
            lastManualOrbit = Time.time;
            turnVelocity = 0f;
            recenterRequested = false;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + yaw, 0f);
        }
    }

    private void LateUpdate()
    {
        if (player == null || Time.timeScale == 0f)
            return;

        transform.position = player.position;
        if (IsManualOrbit || playerBody == null ||
            (GameManager.Instance != null && GameManager.Instance.isMissionOver))
        {
            turnVelocity = 0f;
            return;
        }

        Vector3 velocity = playerBody.velocity;
        velocity.y = 0f;
        bool isMoving = movementInputActive || velocity.sqrMagnitude >= 0.01f;
        if (isMoving)
        {
            // Keep the camera heading steady while moving so diagonal and multi-key
            // movement always matches the screen. Recenter only after stopping.
            lastMovingTime = Time.time;
            turnVelocity = 0f;
            recenterRequested = true;
            return;
        }

        if (!recenterRequested ||
            Time.time - lastMovingTime < stopRecenterDelay ||
            Time.time - lastManualOrbit < orbitReturnDelay)
            return;

        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        float yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, player.eulerAngles.y,
            ref turnVelocity, turnSmoothTime, maxTurnSpeed, dt);
        if (Mathf.Abs(Mathf.DeltaAngle(yaw, player.eulerAngles.y)) < 0.05f)
        {
            yaw = player.eulerAngles.y;
            turnVelocity = 0f;
            recenterRequested = false;
        }
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    public Vector3 GetMovementForward(bool moving)
    {
        movementInputActive = moving;
        return transform.forward;
    }

    public void ResetMovementHeading()
    {
        movementInputActive = false;
    }
}
