using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraHeading : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField, Min(0.01f)] private float turnSmoothTime = 0.4f;
    [SerializeField, Min(1f)] private float maxTurnSpeed = 120f;
    [SerializeField, Min(0f)] private float orbitReturnDelay = 0.6f;

    public bool IsManualOrbit { get; private set; }

    private CharacterController playerBody;
    private float turnVelocity;
    private float lastManualOrbit = float.NegativeInfinity;
    private Vector3 movementForward;
    private bool movementHeadingValid;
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
        if (IsManualOrbit || Time.time - lastManualOrbit < orbitReturnDelay || playerBody == null ||
            (GameManager.Instance != null && GameManager.Instance.isMissionOver))
            return;

        Vector3 velocity = playerBody.velocity;
        velocity.y = 0f;
        if (velocity.sqrMagnitude >= 0.01f)
            recenterRequested = true;
        if (!recenterRequested)
            return;

        float yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, player.eulerAngles.y,
            ref turnVelocity, turnSmoothTime, maxTurnSpeed, Time.deltaTime);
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
        if (!moving)
        {
            ResetMovementHeading();
            return transform.forward;
        }

        // Keep held movement steady while automatic follow turns the camera behind Eve.
        // Otherwise camera-relative left/right movement would continually turn in circles.
        if (!movementHeadingValid || IsManualOrbit)
        {
            movementForward = transform.forward;
            movementHeadingValid = true;
        }
        return movementForward;
    }

    public void ResetMovementHeading()
    {
        movementHeadingValid = false;
    }
}
