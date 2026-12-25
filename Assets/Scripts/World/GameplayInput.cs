using UnityEngine;
using UnityEngine.InputSystem;

// Desktop controls use the same new Input System as the UI modules. Mobile
// joystick/buttons continue to supply MobileInput; no legacy Input calls remain.
public static class GameplayInput
{
    public static Vector2 Movement => new(
        (Held(Key.D) || Held(Key.RightArrow) ? 1f : 0f) - (Held(Key.A) || Held(Key.LeftArrow) ? 1f : 0f),
        (Held(Key.W) || Held(Key.UpArrow) ? 1f : 0f) - (Held(Key.S) || Held(Key.DownArrow) ? 1f : 0f));

    public static bool CrouchPressed => Pressed(Key.C) || Pressed(Key.LeftCtrl) || Pressed(Key.RightCtrl);
    public static bool SprintHeld => Held(Key.LeftShift);
    public static bool JumpPressed => Pressed(Key.Space);
    public static bool InteractPressed => Pressed(Key.E);
    public static bool ThrowPressed => Pressed(Key.Q);
    public static bool EscapePressed => Pressed(Key.Escape);
    public static bool OrbitHeld => Mouse.current != null && Mouse.current.rightButton.isPressed;
    // Preserve the previous Mouse X axis's 0.1 sensitivity before CameraHeading's multiplier.
    public static float OrbitDelta => Mouse.current != null ? Mouse.current.delta.ReadValue().x * 0.1f : 0f;

    private static bool Held(Key key) => Keyboard.current != null && Keyboard.current[key].isPressed;
    private static bool Pressed(Key key) => Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
}
