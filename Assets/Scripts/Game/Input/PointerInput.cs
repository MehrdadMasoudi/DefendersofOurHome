using UnityEngine;
using UnityEngine.InputSystem;

public static class PointerInput
{
    public static Vector2 ScreenPosition => Pointer.current?.position.ReadValue() ?? Vector2.zero;
    public static bool Pressed => Pointer.current?.press.wasPressedThisFrame ?? false;
    public static bool Held => Pointer.current?.press.isPressed ?? false;
    public static bool IsTouch => Pointer.current is Touchscreen;
    public static bool RightClicked => Mouse.current?.rightButton.wasPressedThisFrame ?? false;
    public static bool CancelPressed => KeyPressed(Key.Escape);
    public static bool PausePressed => KeyPressed(Key.P);
    public static bool SpeedPressed => KeyPressed(Key.F);

    public static bool CallWavePressed => KeyPressed(Key.Space);
    public static bool RestartPressed => KeyPressed(Key.R);

    public static bool KeyPressed(Key key) => Keyboard.current?[key].wasPressedThisFrame ?? false;
}
