using UnityEngine;

public static class MobileInput
{
    public static float Horizontal;
    public static float Vertical;
    public static bool CrouchHeld;
    // Kept under the original name for controller compatibility; mobile uses a tap toggle.
    public static bool SprintHeld;
    public static bool InteractPressed;
    public static bool ThrowPressed;
    public static float LookYaw;
    public static bool LookHeld;
    public static bool UseTouch => Application.isMobilePlatform;
    public static bool CanUseControls => Time.timeScale > 0f &&
        (GameManager.Instance == null || !GameManager.Instance.isMissionOver);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForPlay() => Reset();

    public static bool ConsumeInteract()
    {
        bool pressed = InteractPressed;
        InteractPressed = false;
        return pressed;
    }

    public static bool ConsumeThrow()
    {
        bool pressed = ThrowPressed;
        ThrowPressed = false;
        return pressed;
    }

    public static float ConsumeLook()
    {
        float yaw = LookYaw;
        LookYaw = 0f;
        return yaw;
    }

    public static void ResetFrame()
    {
        InteractPressed = ThrowPressed = false;
        LookYaw = 0f;
        LookHeld = false;
    }

    public static void Reset()
    {
        CrouchHeld = false;
        ReleaseHeldControls();
    }

    // Interruptions release fingers without making Eve stand up from cover.
    public static void ReleaseHeldControls()
    {
        Horizontal = Vertical = 0f;
        SprintHeld = false;
        ResetFrame();
    }
}
