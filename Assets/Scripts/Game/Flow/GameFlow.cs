using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    private static readonly BestScore Best = new BestScore();

    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;

    private GUIStyle centered;
    private Action pending;
    private bool paused;
    private bool gameOver;
    private bool newBest;
    private int reachedWave;

    private void Start()
    {
        Time.timeScale = 1f;
        economyManager.Economy.LivesDepleted += OnGameOver;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        RunPending();

        if (!gameOver && PointerInput.PausePressed) SetPaused(!paused);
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
        Time.timeScale = paused ? 0f : 1f;
    }

    private void OnGameOver()
    {
        gameOver = true;
        reachedWave = waveManager.CurrentWave;
        newBest = Best.Submit(reachedWave);
        Time.timeScale = 0f;
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        GUI.depth = -100;
        GUI.skin.label.fontSize = 26;
        GUI.skin.button.fontSize = 26;

        if (gameOver) DrawGameOver();
        else if (paused) DrawPaused();
        else DrawPauseButton();
    }

    private void DrawPauseButton()
    {
        if (GUI.Button(new Rect(Screen.width / 2f - 90f, 10f, 180f, 44f), "Pause (P)"))
            pending = () => SetPaused(true);
    }

    private void DrawPaused()
    {
        BeginOverlay();
        Title("Paused");

        if (GUILayout.Button("Resume", GUILayout.Height(56f))) pending = () => SetPaused(false);
        if (GUILayout.Button("Restart", GUILayout.Height(56f))) pending = Restart;

        EndOverlay();
    }

    private void DrawGameOver()
    {
        BeginOverlay();
        Title("Game over");

        GUILayout.Label("Wave reached: " + reachedWave, Centered());
        GUILayout.Label("Best: " + Best.Best + (newBest ? "  (new best!)" : string.Empty), Centered());

        if (GUILayout.Button("Restart", GUILayout.Height(56f))) pending = Restart;

        EndOverlay();
    }

    private void BeginOverlay()
    {
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Button(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none, GUIStyle.none);

        Rect panel = new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 160f, 400f, 320f);
        GUILayout.BeginArea(panel, GUI.skin.box);
    }

    private void EndOverlay()
    {
        GUILayout.EndArea();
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
