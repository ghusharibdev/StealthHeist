public static class MobileInput
{
    public static float Horizontal;
    public static float Vertical;
    public static bool CrouchHeld;
    public static bool InteractPressed;
    public static bool UseTouch;
    public static void ResetFrame() { InteractPressed = false; }
}