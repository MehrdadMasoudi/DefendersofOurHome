using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChoicePanel : MonoBehaviour
{
    private const float FadeSeconds = 0.25f;

    [SerializeField] private EconomyManager economyManager;

    private ChoiceEvent current;
    private Action<ChoiceOption> onChosen;
    private Action pending;
    private float openedAt;

    public bool IsOpen => current != null;

    private bool IsPaused => GameFlow.Instance != null && GameFlow.Instance.Paused;

    // ---- Palette ---------------------------------------------------------
    private static readonly Color Scrim = new Color(0.04f, 0.03f, 0.06f, 0.78f);
    private static readonly Color PanelFill = new Color(0.11f, 0.10f, 0.14f, 0.97f);
    private static readonly Color PanelHover = new Color(0.17f, 0.15f, 0.22f, 1f);
    private static readonly Color PanelDisabled = new Color(0.09f, 0.09f, 0.11f, 0.85f);
    private static readonly Color Border = new Color(0.30f, 0.27f, 0.38f, 1f);
    private static readonly Color BorderHover = new Color(0.85f, 0.70f, 0.35f, 1f);
    private static readonly Color Accent = new Color(0.95f, 0.78f, 0.38f, 1f);
    private static readonly Color TextPrimary = new Color(0.93f, 0.91f, 0.96f, 1f);
    private static readonly Color TextMuted = new Color(0.60f, 0.58f, 0.66f, 1f);
    private static readonly Color TextGood = new Color(0.55f, 0.85f, 0.55f, 1f);
    private static readonly Color TextBad = new Color(0.90f, 0.45f, 0.45f, 1f);
    private static readonly Color Divider = new Color(0.24f, 0.22f, 0.30f, 1f);

    public void Open(ChoiceEvent choice, Action<ChoiceOption> callback)
    {
        current = choice;
        onChosen = callback;
        openedAt = Time.unscaledTime;
        GuiInput.ModalOwner = this;
    }

    private void OnDisable()
    {
        if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
    }

    private void Update()
    {
        ReadHotkeys();

        Action action = pending;
        pending = null;
        action?.Invoke();
    }

    private void ReadHotkeys()
    {
        if (current == null || IsPaused || Time.unscaledTime - openedAt < FadeSeconds) return;

        for (int i = 0; i < current.options.Length; i++)
        {
            ChoiceOption option = current.options[i];
            if (CanAfford(option) && PointerInput.KeyPressed(Key.Digit1 + i)) pending = () => Choose(option);
        }
    }

    private void OnGUI()
    {
        if (current == null || IsPaused) return;

        GUI.depth = -100;
        float s = PixelUI.Scale;
        float fade = Mathf.Clamp01((Time.unscaledTime - openedAt) / FadeSeconds);
        int count = current.options.Length;

        GUI.color = new Color(1f, 1f, 1f, fade);
        PixelUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), Scrim);

        float gap = 24f * s;
        float width = Mathf.Min(300f * s, (Screen.width - gap * (count + 1)) / count);
        float height = 320f * s;
        float left = (Screen.width - width * count - gap * (count - 1)) / 2f;
        float top = Screen.height / 2f - height / 2f + 60f * s + (1f - Easing.OutBack(fade)) * 40f * s;

        Rect header = new Rect(Screen.width / 2f - 360f * s, top - 190f * s, 720f * s, 160f * s);
        PixelUI.Panel(header, PanelFill, Border);
        PixelUI.Text(new Rect(header.x, header.y + 16f * s, header.width, 56f * s), current.title, 36, Accent);
        PixelUI.Text(new Rect(header.x + 24f * s, header.y + 76f * s, header.width - 48f * s, 68f * s), current.description, 20, TextMuted);

        for (int i = 0; i < count; i++)
            DrawCard(current.options[i], i, new Rect(left + i * (width + gap), top, width, height));

        GUI.color = Color.white;
    }

    private void DrawCard(ChoiceOption option, int index, Rect card)
    {
        float s = PixelUI.Scale;
        bool affordable = CanAfford(option);
        bool hovered = affordable && card.Contains(GuiInput.MousePosition);

        if (hovered) card.y -= 8f * s;

        Color fill = !affordable ? PanelDisabled : hovered ? PanelHover : PanelFill;
        Color edge = hovered ? BorderHover : Border;

        PixelUI.Panel(card, fill, edge);

        // Accent stripe on hover
        if (hovered)
            PixelUI.Box(new Rect(card.x, card.y, 4f * s, card.height), Accent);

        float x = card.x + 18f * s;
        float width = card.width - 36f * s;

        PixelUI.Text(new Rect(x, card.y + 24f * s, width, 70f * s), option.label, 24, affordable ? TextPrimary : TextMuted);
        PixelUI.Box(new Rect(x, card.y + 104f * s, width, 2f * s), Divider);
        DrawEffects(option, new Rect(x, card.y + 122f * s, width, 140f * s));

        string footer = affordable ? (PointerInput.IsTouch ? "Tap to choose" : "[" + (index + 1) + "]") : "Not enough gold";
        PixelUI.Text(new Rect(x, card.yMax - 52f * s, width, 34f * s), footer, 18, affordable ? Accent : TextBad);

        if (GuiInput.Button(card, GUIContent.none, GUIStyle.none, this) && affordable)
            pending = () => Choose(option);
    }

    private static void DrawEffects(ChoiceOption option, Rect area)
    {
        if (!string.IsNullOrEmpty(option.description) || option.effects == null || option.effects.Length == 0)
        {
            PixelUI.Text(area, option.Summary(), 19, TextMuted, TextAnchor.UpperCenter);
            return;
        }

        foreach (ChoiceEffect effect in option.effects)
        {
            string line = effect.Describe();
            float height = PixelUI.Height(line, 19, area.width);

            PixelUI.Text(new Rect(area.x, area.y, area.width, height), line, 19, ColorFor(effect.kind), TextAnchor.UpperCenter);
            area.y += height + 8f * PixelUI.Scale;
        }
    }

    private static Color ColorFor(ChoiceEffectKind kind)
    {
        switch (kind)
        {
            case ChoiceEffectKind.GainGold:
            case ChoiceEffectKind.GainLives:
            case ChoiceEffectKind.DamageBoost:
            case ChoiceEffectKind.GoldBoost: return TextGood;
            case ChoiceEffectKind.GambleGold: return Accent;
            default: return TextBad;
        }
    }

    private bool CanAfford(ChoiceOption option)
    {
        return economyManager != null && economyManager.Economy.Gold >= option.RequiredGold();
    }

    private void Choose(ChoiceOption option)
    {
        if (current == null) return;

        Action<ChoiceOption> callback = onChosen;

        current = null;
        if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
        onChosen = null;

        callback?.Invoke(option);
    }
}