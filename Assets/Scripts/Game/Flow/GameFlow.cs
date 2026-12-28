using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-10)]
public class GameFlow : MonoBehaviour
{
    private const string BestWaveKey = "BestWave";

    private static BestScore Best;

    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;

    private BuildManager buildManager;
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
        Best = new BestScore(PlayerPrefs.GetInt(BestWaveKey));
        buildManager = FindAnyObjectByType<BuildManager>();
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
        if (PointerInput.PausePressed || BackPausePressed()) TogglePause();
        if (PointerInput.SpeedPressed && !paused) CycleSpeedAndApply();
    }

    private bool BackPausePressed() =>
        PointerInput.CancelPressed && (paused || buildManager == null || !buildManager.HasSelection);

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
        if (newBest)
        {
            PlayerPrefs.SetInt(BestWaveKey, reachedWave);
            PlayerPrefs.Save();
        }
        Time.timeScale = 0f;
        GameOverRaised?.Invoke();
    }
}