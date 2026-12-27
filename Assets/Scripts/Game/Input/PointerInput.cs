using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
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

    private static readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    public static bool IsOverUI(Vector2 screenPosition)
    {
        EventSystem system = EventSystem.current;
        if (system == null) return false;

        uiHits.Clear();
        system.RaycastAll(new PointerEventData(system) { position = screenPosition }, uiHits);
        return uiHits.Count > 0;
    }

    public static bool KeyPressed(Key key) => Keyboard.current?[key].wasPressedThisFrame ?? false;
}
