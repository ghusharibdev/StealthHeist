using UnityEngine;

public static class MobileInput
{
    public static float Horizontal;
    public static float Vertical;
    public static bool CrouchHeld;
    public static bool InteractPressed;
    public static bool ThrowPressed;
    public static float LookYaw;
    public static bool UseTouch => Application.isMobilePlatform;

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
    }

    public static void Reset()
    {
        Horizontal = Vertical = 0f;
        CrouchHeld = false;
        ResetFrame();
    }
}
