using UnityEngine;

public static class PointerInput
{
#if ENABLE_LEGACY_INPUT_MANAGER
    public static Vector2 ScreenPosition => Input.mousePosition;
    public static bool LeftClicked => Input.GetMouseButtonDown(0);
    public static bool RightClicked => Input.GetMouseButtonDown(1);
    public static bool CancelPressed => Input.GetKeyDown(KeyCode.Escape);
    public static bool PausePressed => Input.GetKeyDown(KeyCode.P);
    public static bool SpeedPressed => Input.GetKeyDown(KeyCode.F);
#else
    public static Vector2 ScreenPosition => Vector2.zero;
    public static bool LeftClicked => false;
    public static bool RightClicked => false;
    public static bool CancelPressed => false;
    public static bool PausePressed => false;
    public static bool SpeedPressed => false;
#endif
}
