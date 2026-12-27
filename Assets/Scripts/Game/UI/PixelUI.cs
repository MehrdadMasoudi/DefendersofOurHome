using UnityEngine;

public static class PixelUI
{
    public static readonly Color Outline = new Color32(24, 20, 28, 255);
    public static readonly Color Dark = new Color32(43, 34, 40, 245);
    public static readonly Color Fill = new Color32(84, 61, 52, 255);
    public static readonly Color Highlight = new Color32(122, 87, 63, 255);
    public static readonly Color Disabled = new Color32(68, 64, 68, 255);
    public static readonly Color Edge = new Color32(176, 137, 92, 255);
    public static readonly Color Gold = new Color32(250, 205, 90, 255);
    public static readonly Color Light = new Color32(244, 232, 208, 255);
    public static readonly Color Good = new Color32(140, 215, 110, 255);
    public static readonly Color Bad = new Color32(235, 110, 100, 255);

    private static GUIStyle style;
    private static Font font;

    public static float Scale => Mathf.Clamp(Screen.height / 1080f, 0.8f, 2f);

    public static void Box(Rect rect, Color color)
    {
        if (Event.current.type != EventType.Repaint) return;

        Color previous = GUI.color;
        GUI.color = color * new Color(1f, 1f, 1f, previous.a);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    public static void Panel(Rect rect, Color fill, Color edge)
    {
        float p = Mathf.Max(2f, Mathf.Round(4f * Scale));

        Notched(new Rect(rect.x + p, rect.y + p, rect.width, rect.height), new Color(0f, 0f, 0f, 0.35f), p);
        Notched(rect, Outline, p);
        Box(Shrink(rect, p), edge);
        Box(Shrink(rect, p * 2f), fill);
        Box(new Rect(rect.x + p * 2f, rect.y + p * 2f, rect.width - p * 4f, p), new Color(1f, 1f, 1f, 0.08f));
    }

    public static bool Button(Rect rect, string label, object owner, int size = 24)
    {
        bool allowed = GUI.enabled && (GuiInput.ModalOwner == null || GuiInput.ModalOwner == owner);
        bool hovered = allowed && rect.Contains(GuiInput.MousePosition);

        Panel(rect, !GUI.enabled ? Disabled : hovered ? Highlight : Fill, hovered ? Gold : Edge);
        Text(rect, label, size, hovered ? Gold : Light);

        return GuiInput.Button(rect, GUIContent.none, GUIStyle.none, owner);
    }

    public static void Text(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        if (Event.current.type != EventType.Repaint) return;

        GUIStyle label = Style(size, anchor);
        float offset = Mathf.Max(1f, Mathf.Round(2f * Scale));

        label.normal.textColor = Outline;
        GUI.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), text, label);
        label.normal.textColor = color;
        GUI.Label(rect, text, label);
    }

    public static float Height(string text, int size, float width)
    {
        return Style(size, TextAnchor.UpperLeft).CalcHeight(new GUIContent(text), width);
    }

    private static GUIStyle Style(int size, TextAnchor anchor)
    {
        if (font == null) font = Resources.Load<Font>("PixelFont");
        if (style == null) style = new GUIStyle { wordWrap = true, fontStyle = FontStyle.Bold };

        style.font = font != null ? font : GUI.skin.font;
        style.fontSize = Mathf.RoundToInt(size * Scale);
        style.alignment = anchor;
        return style;
    }

    private static void Notched(Rect rect, Color color, float p)
    {
        Box(new Rect(rect.x + p, rect.y, rect.width - p * 2f, p), color);
        Box(new Rect(rect.x, rect.y + p, rect.width, rect.height - p * 2f), color);
        Box(new Rect(rect.x + p, rect.yMax - p, rect.width - p * 2f, p), color);
    }

    private static Rect Shrink(Rect rect, float amount)
    {
        return new Rect(rect.x + amount, rect.y + amount, rect.width - amount * 2f, rect.height - amount * 2f);
    }
}
