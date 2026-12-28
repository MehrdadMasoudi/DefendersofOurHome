using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public static class PointerInput
{
    public static Vector2 ScreenPosition => ActiveTouch()?.position.ReadValue() ?? Pointer.current?.position.ReadValue() ?? Vector2.zero;
    public static bool Pressed => ActiveTouch()?.press.wasPressedThisFrame ?? Pointer.current?.press.wasPressedThisFrame ?? false;
    public static bool Held => ActiveTouch() != null || (Pointer.current?.press.isPressed ?? false);
    public static bool IsTouch => Application.isMobilePlatform || Pointer.current is Touchscreen;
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

    private static TouchControl ActiveTouch()
    {
        if (Touchscreen.current == null) return null;

        TouchControl held = null;

        foreach (TouchControl touch in Touchscreen.current.touches)
        {
            if (touch.press.wasPressedThisFrame) return touch;
            if (held == null && touch.press.isPressed) held = touch;
        }

        return held;
    }

    public static bool KeyPressed(Key key) => Keyboard.current?[key].wasPressedThisFrame ?? false;
}
