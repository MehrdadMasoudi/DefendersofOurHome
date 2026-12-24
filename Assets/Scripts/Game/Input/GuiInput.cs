using System.Collections.Generic;
using UnityEngine;

public static class GuiInput
{
    private static List<Rect> drawn = new List<Rect>();
    private static List<Rect> previous = new List<Rect>();
    private static int drawnFrame;
    private static int consumedFrame;

    public static object ModalOwner { get; set; }

    public static Vector2 MousePosition => GUIUtility.ScreenToGUIPoint(ToGui(PointerInput.ScreenPosition));

    public static bool IsOverButton(Vector2 screenPosition)
    {
        if (Time.frameCount - drawnFrame > 1) return false;

        List<Rect> rects = drawnFrame == Time.frameCount ? previous : drawn;
        Vector2 point = ToGui(screenPosition);

        return rects.Exists(rect => rect.Contains(point));
    }

    public static bool Button(Rect rect, string text) => Button(rect, new GUIContent(text), GUI.skin.button);

    public static bool LayoutButton(string text, object owner, params GUILayoutOption[] options) =>
        LayoutButton(new GUIContent(text), GUI.skin.button, owner, options);

    public static bool LayoutButton(GUIContent content, GUIStyle style, object owner, params GUILayoutOption[] options) =>
        Button(GUILayoutUtility.GetRect(content, style, options), content, style, owner);

    public static bool Button(Rect rect, GUIContent content, GUIStyle style, object owner = null)
    {
        if (Event.current.type != EventType.Repaint) return false;

        Remember(rect);

        bool allowed = GUI.enabled && (ModalOwner == null || ModalOwner == owner);
        bool hovered = allowed && rect.Contains(MousePosition);
        style.Draw(rect, content, hovered, hovered && PointerInput.Held, false, false);

        if (!hovered || !PointerInput.Pressed || consumedFrame == Time.frameCount) return false;

        consumedFrame = Time.frameCount;
        return true;
    }

    private static Vector2 ToGui(Vector2 screenPosition) => new Vector2(screenPosition.x, Screen.height - screenPosition.y);

    private static void Remember(Rect rect)
    {
        if (drawnFrame != Time.frameCount)
        {
            (drawn, previous) = (previous, drawn);
            drawn.Clear();
            drawnFrame = Time.frameCount;
        }

        Vector2 position = GUIUtility.GUIToScreenPoint(rect.position);
        drawn.Add(new Rect(position, rect.size));
    }
}
