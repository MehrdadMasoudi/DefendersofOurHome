using System;
using UnityEngine;

[RequireComponent(typeof(GameFlow))]
public class PauseMenu : MonoBehaviour
{
    private GameFlow flow;
    private object previousOwner;
    private Action pending;
    private bool open;
    private bool confirmRestart;

    // ---- Palette (matches ChoicePanel) ----------------------------------
    private static readonly Color Scrim = new Color(0.04f, 0.03f, 0.06f, 0.78f);
    private static readonly Color PanelFill = new Color(0.11f, 0.10f, 0.14f, 0.97f);
    private static readonly Color Border = new Color(0.30f, 0.27f, 0.38f, 1f);
    private static readonly Color Accent = new Color(0.95f, 0.78f, 0.38f, 1f);
    private static readonly Color TextPrimary = new Color(0.93f, 0.91f, 0.96f, 1f);
    private static readonly Color TextMuted = new Color(0.60f, 0.58f, 0.66f, 1f);

    private void Awake()
    {
        flow = GetComponent<GameFlow>();
        flow.PauseChanged += OnPauseChanged;
    }

    private void OnDestroy()
    {
        flow.PauseChanged -= OnPauseChanged;
        if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
    }

    private void OnPauseChanged(bool paused)
    {
        open = paused;
        confirmRestart = false;

        if (paused)
        {
            previousOwner = GuiInput.ModalOwner;
            GuiInput.ModalOwner = this;
        }
        else if (ReferenceEquals(GuiInput.ModalOwner, this))
        {
            GuiInput.ModalOwner = previousOwner;
        }
    }

    private void Update()
    {
        Action action = pending;
        pending = null;
        action?.Invoke();
    }

    private void OnGUI()
    {
        if (!open || flow.GameOver) return;

        GUI.depth = -200;
        float s = PixelUI.Scale;

        PixelUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), Scrim);

        Rect panel = new Rect(Screen.width / 2f - 210f * s, Screen.height / 2f - 230f * s, 420f * s, 460f * s);
        PixelUI.Panel(panel, PanelFill, Border);
        PixelUI.Text(new Rect(panel.x, panel.y + 24f * s, panel.width, 60f * s), "PAUSED", 40, Accent);

        if (Row(panel, 0, "Resume")) pending = flow.Resume;
        if (Row(panel, 1, confirmRestart ? "Restart? Click again" : "Restart")) pending = RequestRestart;
        if (Row(panel, 2, AudioListener.volume > 0f ? "Sound: On" : "Sound: Off")) pending = ToggleSound;
        if (Row(panel, 3, "Main Menu")) pending = MainMenu.ReturnToMenu;
    }

    private bool Row(Rect panel, int index, string label)
    {
        float s = PixelUI.Scale;
        Rect rect = new Rect(panel.x + 50f * s, panel.y + (110f + index * 82f) * s, panel.width - 100f * s, 64f * s);

        return PixelUI.Button(rect, label, this);
    }

    private void RequestRestart()
    {
        if (confirmRestart) flow.Restart();
        else confirmRestart = true;
    }

    private void ToggleSound()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
    }
}