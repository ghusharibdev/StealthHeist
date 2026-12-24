using Unity.Cinemachine;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class UprightGameplayCamera : CinemachineExtension
{
    [SerializeField, Min(0.1f)] private float distance = 4.35f;
    [SerializeField] private float focusHeight = 1.36f;
    [SerializeField] private float shoulder = 0.38f;
    [SerializeField, Range(0, 45)] private float downwardPitch = 14f;
    [SerializeField, Min(0.01f)] private float radius = 0.20f;
    [SerializeField, Min(0.01f)] private float recoveryTime = 0.23f;
    [SerializeField, Min(0f)] private float followSmoothTime = 0.08f;
    [SerializeField] private LayerMask obstacles;

    private float armLength;
    private float recoveryDelay;
    private Vector3 smoothedFocus;

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase camera, CinemachineCore.Stage stage,
        ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize || camera.Follow == null)
            return;

        // Build aim from orbit yaw and a fixed pitch. Collision only changes arm length.
        // A close wall can never move the camera past its aim point and invert the view.
        var target = camera.Follow;
        var rotation = Quaternion.Euler(downwardPitch, target.eulerAngles.y, 0f);
        var desiredFocus = target.position + Vector3.up * focusHeight;
        bool reset = !camera.PreviousStateIsValid || deltaTime < 0f ||
            (desiredFocus - smoothedFocus).sqrMagnitude > 25f;
        if (reset || followSmoothTime <= 0f)
            smoothedFocus = desiredFocus;
        else if (deltaTime > 0f)
            smoothedFocus = Vector3.Lerp(smoothedFocus, desiredFocus,
                1f - Mathf.Exp(-deltaTime / followSmoothTime));

        var focus = smoothedFocus;
        var offset = rotation * new Vector3(shoulder, 0f, -distance);
        float desiredLength = offset.magnitude;
        Vector3 direction = offset / desiredLength;

        float clearance = desiredLength;
        if (Physics.SphereCast(focus, radius, direction, out var hit, desiredLength, obstacles,
                QueryTriggerInteraction.Ignore))
            clearance = Mathf.Max(0.025f, hit.distance - 0.035f);

        if (reset)
        {
            armLength = clearance;
            recoveryDelay = 0f;
        }
        else if (clearance < armLength)
        {
            armLength = clearance;
            recoveryDelay = 0.09f;
        }
        else if (recoveryDelay > 0f)
            recoveryDelay -= deltaTime;
        else
            armLength = Mathf.Lerp(armLength, clearance, 1f - Mathf.Exp(-deltaTime / recoveryTime));

        state.RawPosition = focus + direction * armLength;
        state.RawOrientation = rotation;
        state.ReferenceUp = Vector3.up;
        state.PositionCorrection = Vector3.zero;
        state.OrientationCorrection = Quaternion.identity;
        state.BlendHint |= CameraState.BlendHints.IgnoreLookAtTarget;
    }
}
