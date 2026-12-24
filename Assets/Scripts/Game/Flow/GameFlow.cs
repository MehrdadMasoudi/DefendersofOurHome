using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    private const float FadeSeconds = 0.3f;
    private static readonly BestScore Best = new BestScore();

    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;

    private GUIStyle centered;
    private Action pending;
    private float overlayStart;
    private bool paused;
    private bool gameOver;
    private bool newBest;
    private int reachedWave;

    private void Start()
    {
        Time.timeScale = GameSpeed.Multiplier;
        economyManager.Economy.LivesDepleted += OnGameOver;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
    }

    private void Update()
    {
        RunPending();

        if (gameOver) return;

        if (PointerInput.PausePressed && (GuiInput.ModalOwner == null || paused)) SetPaused(!paused);
        if (PointerInput.SpeedPressed && !paused) CycleSpeed();
    }

    private void RunPending()
    {
        if (pending == null) return;

        Action action = pending;
        pending = null;
        action();
    }

    private void SetPaused(bool value)
    {
        paused = value;
        UpdateModal();
        overlayStart = Time.unscaledTime;
        Time.timeScale = paused ? 0f : GameSpeed.Multiplier;
    }

    private void UpdateModal()
    {
        if (paused) GuiInput.ModalOwner = this;
        else if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
    }

    private void CycleSpeed()
    {
        GameSpeed.Cycle();
        Time.timeScale = GameSpeed.Multiplier;
    }

    private void OnGameOver()
    {
        gameOver = true;
        GuiInput.ModalOwner = this;
        overlayStart = Time.unscaledTime;
        reachedWave = waveManager.CurrentWave;
        newBest = Best.Submit(reachedWave);
        Time.timeScale = 0f;
    }

    private void Restart()
    {
        Time.timeScale = GameSpeed.Multiplier;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        GUI.depth = -100;
        GUI.skin.label.fontSize = 26;
        GUI.skin.button.fontSize = 26;

        if (gameOver) DrawGameOver();
        else if (paused) DrawPaused();
        else DrawTopButtons();
    }

    private void DrawTopButtons()
    {
        if (GuiInput.Button(new Rect(Screen.width / 2f - 90f, 10f, 180f, 44f), "Pause (P)"))
            pending = () => SetPaused(true);

        if (GuiInput.Button(new Rect(Screen.width / 2f + 100f, 10f, 150f, 44f), "Speed x" + GameSpeed.Level + " (F)"))
            pending = CycleSpeed;
    }

    private void DrawPaused()
    {
        BeginOverlay();
        Title("Paused");

        if (GuiInput.LayoutButton("Resume", this, GUILayout.Height(56f))) pending = () => SetPaused(false);
        if (GuiInput.LayoutButton("Restart", this, GUILayout.Height(56f))) pending = Restart;

        EndOverlay();
    }

    private void DrawGameOver()
    {
        BeginOverlay();
        Title("Game over");

        GUILayout.Label("Wave reached: " + reachedWave, Centered());
        GUILayout.Label("Best: " + Best.Best + (newBest ? "  (new best!)" : string.Empty), Centered());

        if (GuiInput.LayoutButton("Restart", this, GUILayout.Height(56f))) pending = Restart;

        EndOverlay();
    }

    private void BeginOverlay()
    {
        float fade = Mathf.Clamp01(
        (Time.unscaledTime - overlayStart) / FadeSeconds
        );

        GUI.color = new Color(0f, 0f, 0f, 0.6f * fade);
        GUI.DrawTexture(
            new Rect(0f, 0f, Screen.width, Screen.height),
            Texture2D.whiteTexture
        );

        GUI.color = new Color(1f, 1f, 1f, fade);

        Rect panel = new Rect(
            Screen.width / 2f - 200f,
            Screen.height / 2f - 160f,
            400f,
            320f
        );

        GUILayout.BeginArea(panel, GUI.skin.box);
    }

    private void EndOverlay()
    {
        GUILayout.EndArea();
        GUI.color = Color.white;
    }

    private void Title(string text)
    {
        GUILayout.Space(10f);
        GUILayout.Label(text, Centered());
        GUILayout.Space(10f);
    }

    private GUIStyle Centered()
    {
        if (centered == null)
        {
            centered = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 30 };
        }

        return centered;
    }
}
