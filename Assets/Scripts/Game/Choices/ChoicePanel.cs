using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ChoicePanel : MonoBehaviour
{
    private const float FadeSeconds = 0.25f;
    private const int SortingOrder = 150;
    private const float CardWidth = 360f;
    private const float CardGap = 32f;

    [SerializeField] private EconomyManager economyManager;

    private ChoiceEvent current;
    private Action<ChoiceOption> onChosen;
    private CanvasGroup view;
    private float openedAt;

    public bool IsOpen => current != null;

    private bool IsPaused => GameFlow.Instance != null && GameFlow.Instance.Paused;
    private bool IsReady => !IsPaused && Time.unscaledTime - openedAt >= FadeSeconds;

    public void Open(ChoiceEvent choice, Action<ChoiceOption> callback)
    {
        current = choice;
        onChosen = callback;
        openedAt = Time.unscaledTime;
        Build();
    }

    private void OnDisable() => Close();

    private void Update()
    {
        if (current == null) return;

        view.alpha = IsPaused ? 0f : Mathf.Clamp01((Time.unscaledTime - openedAt) / FadeSeconds);
        view.blocksRaycasts = !IsPaused;

        if (!IsReady) return;

        for (int i = 0; i < current.options.Length; i++)
        {
            if (!PointerInput.KeyPressed(Key.Digit1 + i)) continue;

            Choose(current.options[i]);
            return;
        }
    }

    private void Build()
    {
        view = UiKit.Canvas("ChoiceCanvas", transform, SortingOrder);
        view.alpha = 0f;
        UiKit.Fill(view.transform, UiKit.Scrim);

        Transform header = UiKit.Frame(view.transform, new Vector2(0f, 310f), new Vector2(1000f, 220f)).transform;
        UiKit.Label(header, current.title, 48f, UiKit.Accent, new Vector2(0f, 60f), new Vector2(960f, 64f));
        UiKit.Label(header, current.description, 28f, UiKit.Muted, new Vector2(0f, -10f), new Vector2(950f, 76f));
        UiKit.Label(header, "Gold: " + economyManager.Economy.Gold, 26f, UiKit.Text, new Vector2(0f, -80f), new Vector2(950f, 40f));

        int count = current.options.Length;

        for (int i = 0; i < count; i++)
            BuildCard(current.options[i], i, (i - (count - 1) / 2f) * (CardWidth + CardGap));
    }

    private void BuildCard(ChoiceOption option, int index, float x)
    {
        bool affordable = CanAfford(option);
        Image card = UiKit.Frame(view.transform, new Vector2(x, -100f), new Vector2(CardWidth, 460f));
        UiKit.Button(card, () => { if (IsReady) Choose(option); }).interactable = affordable;

        UiKit.Label(card.transform, option.label, 34f, affordable ? UiKit.Text : UiKit.Muted,
            new Vector2(0f, 160f), new Vector2(CardWidth - 40f, 100f));
        BuildEffects(card.transform, option);

        string footer = !affordable ? "Not enough gold" : PointerInput.IsTouch ? "Tap to choose" : "[" + (index + 1) + "]";
        UiKit.Label(card.transform, footer, 26f, affordable ? UiKit.Accent : UiKit.Bad,
            new Vector2(0f, -180f), new Vector2(CardWidth - 40f, 50f));
    }

    private void BuildEffects(Transform card, ChoiceOption option)
    {
        UiKit.Label(card, Describe(option), 28f, UiKit.Muted, new Vector2(0f, -20f), new Vector2(CardWidth - 40f, 240f))
            .richText = true;
    }

    private static string Describe(ChoiceOption option)
    {
        if (!string.IsNullOrEmpty(option.description) || option.effects == null || option.effects.Length == 0)
            return option.Summary();

        List<string> lines = new List<string>();

        foreach (ChoiceEffect effect in option.effects)
            lines.Add("<color=#" + ColorUtility.ToHtmlStringRGB(ColorFor(effect.kind)) + ">" + effect.Describe() + "</color>");

        return string.Join("\n", lines);
    }

    private static Color ColorFor(ChoiceEffectKind kind)
    {
        switch (kind)
        {
            case ChoiceEffectKind.GainGold:
            case ChoiceEffectKind.GainLives:
            case ChoiceEffectKind.DamageBoost:
            case ChoiceEffectKind.GoldBoost: return new Color(0.55f, 0.85f, 0.55f);
            case ChoiceEffectKind.GambleGold: return UiKit.Accent;
            default: return UiKit.Bad;
        }
    }

    private bool CanAfford(ChoiceOption option)
    {
        return economyManager != null && economyManager.Economy.Gold >= option.RequiredGold();
    }

    private void Choose(ChoiceOption option)
    {
        if (current == null || !CanAfford(option)) return;

        Action<ChoiceOption> callback = onChosen;

        Close();
        callback?.Invoke(option);
    }

    private void Close()
    {
        current = null;
        onChosen = null;

        if (view != null) Destroy(view.gameObject);
        view = null;
    }
}
