using System;
using UnityEngine;

public class ChoicePanel : MonoBehaviour
{
    private const float FadeSeconds = 0.25f;

    [SerializeField] private EconomyManager economyManager;

    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle optionStyle;
    private ChoiceEvent current;
    private Action<ChoiceOption> onChosen;
    private Action pending;
    private float openedAt;

    public bool IsOpen => current != null;

    public void Open(ChoiceEvent choice, Action<ChoiceOption> callback)
    {
        current = choice;
        onChosen = callback;
        openedAt = Time.unscaledTime;
    }

    private void Update()
    {
        if (pending == null) return;

        Action action = pending;
        pending = null;
        action();
    }

    private void OnGUI()
    {
        if (current == null) return;

        CreateStyles();

        float fade = Mathf.Clamp01((Time.unscaledTime - openedAt) / FadeSeconds);
        float scale = Mathf.Clamp(Screen.height / 1080f, 0.8f, 2f);

        // Draw on top of other IMGUI scripts.
        GUI.depth = -100;

        // Dimmer: pixels only. Never consumes input (Repaint only).
        if (Event.current.type == EventType.Repaint)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.6f * fade);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        float width = Mathf.Min(Screen.width - 40f, 720f * scale);
        float height = Mathf.Min(Screen.height - 40f, (260f + current.options.Length * 130f) * scale);
        Rect panel = new Rect(
            (Screen.width - width) / 2f,
            (Screen.height - height) / 2f,
            width,
            height);

        // Block clicks that land OUTSIDE the panel so the game behind
        // doesn't react. Clicks INSIDE the panel are left for GUILayout.
        Event e = Event.current;
        if (e != null &&
            (e.type == EventType.MouseDown || e.type == EventType.MouseUp) &&
            !panel.Contains(e.mousePosition))
        {
            e.Use();
        }

        GUI.color = new Color(1f, 1f, 1f, fade);
        GUILayout.BeginArea(panel, GUI.skin.box);

        titleStyle.fontSize = Mathf.RoundToInt(34f * scale);
        textStyle.fontSize = Mathf.RoundToInt(22f * scale);
        optionStyle.fontSize = Mathf.RoundToInt(22f * scale);

        GUILayout.Space(8f * scale);
        GUILayout.Label(current.title, titleStyle);
        GUILayout.Label(current.description, textStyle);
        GUILayout.Space(10f * scale);

        foreach (ChoiceOption option in current.options)
            DrawOption(option, scale);

        GUILayout.EndArea();
        GUI.color = Color.white;
    }

    private void DrawOption(ChoiceOption option, float scale)
    {
        bool affordable = economyManager != null &&
                          economyManager.Economy.Gold >= option.RequiredGold();

        GUI.enabled = affordable;

        string text = option.label + "\n" + option.Summary();

        if (GUILayout.Button(text, optionStyle, GUILayout.MinHeight(100f * scale)))
        {
            ChoiceOption chosen = option;
            pending = () => Choose(chosen);
        }

        GUI.enabled = true;
    }

    private void Choose(ChoiceOption option)
    {
        Action<ChoiceOption> callback = onChosen;

        current = null;
        onChosen = null;

        if (callback != null) callback(option);
    }

    private void CreateStyles()
    {
        if (titleStyle != null) return;

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
        textStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };
        optionStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true,
            padding = new RectOffset(16, 16, 10, 10)
        };
    }
}