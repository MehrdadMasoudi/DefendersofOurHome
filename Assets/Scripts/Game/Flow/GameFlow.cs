using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameFlow : MonoBehaviour
{
    private static readonly BestScore Best = new BestScore();

    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;

    private bool paused;
    private bool gameOver;
    private bool newBest;
    private int reachedWave;

    public bool Paused => paused;
    public bool GameOver => gameOver;
    public bool NewBest => newBest;
    public int ReachedWave => reachedWave;
    public int BestScoreValue => Best.Best;
    public static GameFlow Instance { get; private set; }

    /// <summary>Fired when paused state changes (for Canvas overlay fade).</summary>
    public event Action<bool> PauseChanged;
    /// <summary>Fired once when game over happens.</summary>
    public event Action GameOverRaised;

    private void Awake()
    {
        Instance = this;
        if (!TryGetComponent(out PauseMenu _)) gameObject.AddComponent<PauseMenu>();
        if (economyManager == null) economyManager = FindAnyObjectByType<EconomyManager>();
        if (waveManager == null) waveManager = FindAnyObjectByType<WaveManager>();
    }

    private void Start()
    {
        Time.timeScale = GameSpeed.Multiplier;
        MainMenu menu = FindAnyObjectByType<MainMenu>(FindObjectsInactive.Include);
        if (menu != null) menu.Initialize(this);

        if (economyManager != null && economyManager.Economy != null)
            economyManager.Economy.LivesDepleted += OnGameOver;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;

        if (economyManager != null && economyManager.Economy != null)
            economyManager.Economy.LivesDepleted -= OnGameOver;

        if (ReferenceEquals(Instance, this)) Instance = null;
    }

    private void Update()
    {
        if (PointerInput.RestartPressed && (paused || gameOver))
        {
            Restart();
            return;
        }

        if (gameOver || MainMenu.IsOpen) return;

        if (PointerInput.CallWavePressed && !paused) waveManager?.RequestEarlyCall();
        if (PointerInput.PausePressed) TogglePause();
        if (PointerInput.SpeedPressed && !paused) CycleSpeedAndApply();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !gameOver) SetPaused(true);
    }

    public void TogglePause() => SetPaused(!paused);

    public void Resume() => SetPaused(false);

    public void CycleSpeedAndApply()
    {
        if (paused || gameOver || MainMenu.IsOpen) return;
        GameSpeed.Cycle();
        Time.timeScale = GameSpeed.Multiplier;
    }

    public void Restart()
    {
        Time.timeScale = GameSpeed.Multiplier;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetPaused(bool value)
    {
        if (paused == value || MainMenu.IsOpen) return;
        paused = value;
        Time.timeScale = paused ? 0f : GameSpeed.Multiplier;
        PauseChanged?.Invoke(paused);
    }

    private void OnGameOver()
    {
        if (gameOver) return;
        gameOver = true;
        reachedWave = waveManager != null ? waveManager.CurrentWave : 0;
        newBest = Best.Submit(reachedWave);
        Time.timeScale = 0f;
        GameOverRaised?.Invoke();
    }
}