using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class HudCanvasController : MonoBehaviour
{
    [Header("Top Bar")]
    public TMP_Text waveLabel;
    public TMP_Text goldLabel;
    public TMP_Text livesLabel;
    public TMP_Text countdownLabel;
    public Button callNextWaveButton;
    public Button pauseButton;
    public TMP_Text pauseLabel;
    public Button speedButton;
    public TMP_Text speedLabel;
    public Image pauseIcon;
    public Image resumeIcon;
    public Image speedIcon;
    public Image callNextWaveIcon;

    [Header("Wave Preview")]
    public RectTransform wavePanelRoot;
    public TMP_Text wavePanelHeader;
    public TMP_Text wavePanelTitle;
    public RectTransform waveRowsContainer;
    public GameObject waveRowPrefab;

    [Header("Boss Bar")]
    public GameObject bossBarRoot;
    public Image bossFill;
    public TMP_Text bossNameLabel;

    [Header("Wave Banner")]
    public CanvasGroup waveBannerGroup;
    public TMP_Text waveBannerTitle;
    public TMP_Text waveBannerSubtitle;

    [Header("Event Banner")]
    public CanvasGroup eventBannerGroup;
    public TMP_Text eventBannerText;

    [Header("Pause Overlay")]
    public CanvasGroup pauseOverlayGroup;
    public Button pauseOverlayResumeButton;
    public Button pauseOverlayRestartButton;

    [Header("Game Over Overlay")]
    public CanvasGroup gameOverOverlayGroup;
    public TMP_Text gameOverWaveLabel;
    public TMP_Text gameOverBestLabel;
    public Button gameOverRestartButton;

    [Header("Managers")]
    public EconomyManager economyManager;
    public WaveManager waveManager;
    public GameFlow gameFlow;

    [Header("Icons (square)")]
    public Texture2D pauseTex;
    public Texture2D resumeTex;
    public Texture2D speedTex;
    public Texture2D callWaveTex;

    // ---- Palette (matches ChoicePanel / RadialMenu) ---------------------
    private static readonly Color TextPrimary = new Color(0.93f, 0.91f, 0.96f, 1f);
    private static readonly Color TextMuted = new Color(0.60f, 0.58f, 0.66f, 1f);
    private static readonly Color Accent = new Color(0.95f, 0.78f, 0.38f, 1f);
    private static readonly Color Good = new Color(0.55f, 0.85f, 0.55f, 1f);
    private static readonly Color Bad = new Color(0.90f, 0.45f, 0.45f, 1f);

    private float shownGold;
    private int lastGold;
    private Color goldTint = TextPrimary;
    private float goldTintLeft;
    private float waveBannerHideAt;
    private float waveBannerShownAt;
    private float eventBannerHideAt;
    private float eventBannerShownAt;
    private int lastWave = -1;
    private string shownPreview;
    private int lastLives;
    private float livesFlashLeft;

    private const float BannerFade = 0.25f;
    private const float WaveBannerFade = 0.3f;
    private const float OverlayFade = 0.25f;
    private const float LivesFlashSeconds = 0.5f;
    private const int LowLives = 5;

    private float pauseOverlayTarget;
    private float pauseOverlayAlpha;
    private float gameOverOverlayTarget;
    private float gameOverOverlayAlpha;

    private void Awake()
    {
        if (economyManager == null) economyManager = FindAnyObjectByType<EconomyManager>();
        if (waveManager == null) waveManager = FindAnyObjectByType<WaveManager>();
        if (gameFlow == null) gameFlow = FindAnyObjectByType<GameFlow>();

        if (callNextWaveButton != null)
            callNextWaveButton.onClick.AddListener(() => waveManager?.RequestEarlyCall());
        if (pauseButton != null)
            pauseButton.onClick.AddListener(() => gameFlow?.TogglePause());
        if (speedButton != null)
            speedButton.onClick.AddListener(() => gameFlow?.CycleSpeedAndApply());

        if (pauseOverlayResumeButton != null)
            pauseOverlayResumeButton.onClick.AddListener(() => gameFlow?.Resume());
        if (pauseOverlayRestartButton != null)
            pauseOverlayRestartButton.onClick.AddListener(() => gameFlow?.Restart());
        if (gameOverRestartButton != null)
            gameOverRestartButton.onClick.AddListener(() => gameFlow?.Restart());

        DisableKeyboardFocus(callNextWaveButton, pauseButton, speedButton, pauseOverlayResumeButton,
            pauseOverlayRestartButton, gameOverRestartButton);

        ApplyIcon(pauseIcon, pauseTex);
        ApplyIcon(resumeIcon, resumeTex);
        ApplyIcon(speedIcon, speedTex);
        ApplyIcon(callNextWaveIcon, callWaveTex);
    }

    private void OnEnable()
    {
        Announcements.Raised += OnAnnouncement;
        if (gameFlow != null)
        {
            gameFlow.PauseChanged += OnPauseChanged;
            gameFlow.GameOverRaised += OnGameOverRaised;
        }
    }

    private void OnDisable()
    {
        Announcements.Raised -= OnAnnouncement;
        if (gameFlow != null)
        {
            gameFlow.PauseChanged -= OnPauseChanged;
            gameFlow.GameOverRaised -= OnGameOverRaised;
        }
    }

    private void Start()
    {
        if (economyManager != null && economyManager.Economy != null)
        {
            lastGold = economyManager.Economy.Gold;
            shownGold = lastGold;
            lastLives = economyManager.Economy.Lives;
        }

        SetGroupAlpha(waveBannerGroup, 0f);
        SetGroupAlpha(eventBannerGroup, 0f);
        SetGroupAlpha(pauseOverlayGroup, 0f);
        SetGroupAlpha(gameOverOverlayGroup, 0f);
        pauseOverlayAlpha = 0f;
        gameOverOverlayAlpha = 0f;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        UpdateEconomy(dt);
        UpdateTopBarLabels();
        RefreshWavePreview();
        RefreshBoss();
        UpdateBanners(dt);
        UpdateOverlay(pauseOverlayGroup, ref pauseOverlayAlpha, pauseOverlayTarget, dt);
        UpdateOverlay(gameOverOverlayGroup, ref gameOverOverlayAlpha, gameOverOverlayTarget, dt);
    }

    private void UpdateEconomy(float dt)
    {
        if (economyManager == null || economyManager.Economy == null) return;

        int gold = economyManager.Economy.Gold;
        if (gold != lastGold)
        {
            goldTint = gold > lastGold ? Good : Bad;
            goldTintLeft = 0.35f;
            lastGold = gold;
        }
        goldTintLeft = Mathf.Max(0f, goldTintLeft - dt);
        shownGold = SmoothValue.Step(shownGold, gold, dt, 8f);

        if (goldLabel != null)
        {
            goldLabel.text = Mathf.RoundToInt(shownGold).ToString();
            goldLabel.color = Color.Lerp(TextPrimary, goldTint, goldTintLeft / 0.35f);
        }
        UpdateLives(dt);
    }

    private void UpdateLives(float dt)
    {
        int lives = economyManager.Economy.Lives;
        if (lives < lastLives) livesFlashLeft = LivesFlashSeconds;
        lastLives = lives;
        livesFlashLeft = Mathf.Max(0f, livesFlashLeft - dt);

        if (livesLabel == null) return;

        bool low = lives > 0 && lives <= LowLives;
        float warning = low ? Mathf.PingPong(Time.unscaledTime * 2f, 1f) : 0f;
        float flash = livesFlashLeft / LivesFlashSeconds;

        livesLabel.text = lives.ToString();
        livesLabel.color = Color.Lerp(TextPrimary, Bad, Mathf.Max(warning, flash));
        livesLabel.rectTransform.localScale = Vector3.one * (1f + flash * 0.35f);
    }

    private void UpdateTopBarLabels()
    {
        if (waveManager != null)
        {
            if (waveLabel != null)
                waveLabel.text = waveManager.IsWaveRunning
                    ? "Wave " + waveManager.CurrentWave + "  ·  " + waveManager.RemainingEnemies + " left"
                    : "Wave " + waveManager.CurrentWave;

            if (countdownLabel != null)
            {
                bool showCd = waveManager.IsInBreak;
                countdownLabel.gameObject.SetActive(showCd);
                if (callNextWaveButton != null) callNextWaveButton.gameObject.SetActive(showCd);
                if (showCd)
                {
                    countdownLabel.text = "Next wave in " + waveManager.BreakRemaining.ToString("0.0") + "s";
                    var lbl = callNextWaveButton != null
                        ? callNextWaveButton.GetComponentInChildren<TMP_Text>()
                        : null;
                    if (lbl != null)
                        lbl.text = "Call next wave (+" + waveManager.EarlyCallBonus + " gold)  [Space]";
                }
            }
        }

        if (gameFlow != null)
        {
            bool paused = gameFlow.Paused;
            if (pauseLabel != null) pauseLabel.text = paused ? "Resume (P)" : "Pause (P)";
            if (pauseIcon != null) pauseIcon.enabled = !paused;
            if (resumeIcon != null) resumeIcon.enabled = paused;
        }

        if (speedLabel != null)
            speedLabel.text = "Speed x" + GameSpeed.Level + " (F)";
    }

    private void RefreshWavePreview()
    {
        if (wavePanelRoot == null || waveManager == null) return;

        if (wavePanelHeader != null)
            wavePanelHeader.text = "Next: wave " + waveManager.UpcomingWave;

        string title = waveManager.UpcomingTitle ?? string.Empty;
        if (wavePanelTitle != null)
        {
            wavePanelTitle.gameObject.SetActive(title.Length > 0);
            wavePanelTitle.text = title;
        }

        var counts = waveManager.UpcomingCounts;
        string preview = waveManager.UpcomingWave.ToString();
        if (counts != null)
        {
            foreach (var entry in counts)
                preview += "|" + entry.Key + entry.Value;
        }
        if (preview == shownPreview) return;
        shownPreview = preview;

        if (waveRowsContainer == null || waveRowPrefab == null) return;
        for (int i = waveRowsContainer.childCount - 1; i >= 0; i--)
            Destroy(waveRowsContainer.GetChild(i).gameObject);

        if (counts != null)
        {
            foreach (var entry in counts)
            {
                var row = Instantiate(waveRowPrefab, waveRowsContainer);
                row.SetActive(true);
                var lbl = row.GetComponentInChildren<TMP_Text>();
                if (lbl != null) lbl.text = entry.Key + "  ×" + entry.Value;
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(waveRowsContainer);
    }

    private void RefreshBoss()
    {
        if (bossBarRoot == null) return;

        Enemy boss = null;
        var enemies = EnemyRegistry.Active;
        if (enemies != null)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e != null && e.Kind == EnemyKind.Boss) { boss = e; break; }
            }
        }

        bossBarRoot.SetActive(boss != null);
        if (boss == null) return;
        if (bossFill != null) bossFill.fillAmount = Mathf.Clamp01(boss.HealthFraction);
        if (bossNameLabel != null) bossNameLabel.text = boss.DisplayName;
    }

    private void OnAnnouncement(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || eventBannerGroup == null || eventBannerText == null) return;
        eventBannerText.text = text;
        eventBannerShownAt = Time.unscaledTime;
        eventBannerHideAt = eventBannerShownAt + 4f;
    }

    private void OnPauseChanged(bool paused)
    {
        pauseOverlayTarget = paused ? 1f : 0f;
    }

    private void OnGameOverRaised()
    {
        if (gameOverWaveLabel != null)
            gameOverWaveLabel.text = "Wave reached: " + (gameFlow != null ? gameFlow.ReachedWave : 0);
        if (gameOverBestLabel != null)
        {
            int best = gameFlow != null ? gameFlow.BestScoreValue : 0;
            bool isNew = gameFlow != null && gameFlow.NewBest;
            gameOverBestLabel.text = "Best: " + best + (isNew ? "  (new best!)" : string.Empty);
        }
        gameOverOverlayTarget = 1f;
    }

    private void UpdateBanners(float dt)
    {
        if (eventBannerGroup != null)
        {
            float rem = eventBannerHideAt - Time.unscaledTime;
            float alpha = 0f;
            if (rem > 0f)
            {
                float elapsed = Time.unscaledTime - eventBannerShownAt;
                alpha = Mathf.Min(Mathf.Clamp01(elapsed / BannerFade), Mathf.Clamp01(rem / BannerFade));
            }
            SetGroupAlpha(eventBannerGroup, alpha, false);
        }

        if (waveBannerGroup != null)
        {
            if (waveManager != null && waveManager.CurrentWave != lastWave &&
                waveManager.IsWaveRunning && waveBannerTitle != null)
            {
                lastWave = waveManager.CurrentWave;
                waveBannerTitle.text = "Wave " + lastWave + " incoming!";
                if (waveBannerSubtitle != null)
                {
                    string t = waveManager.CurrentTitle ?? string.Empty;
                    waveBannerSubtitle.gameObject.SetActive(t.Length > 0);
                    waveBannerSubtitle.text = t;
                }
                waveBannerShownAt = Time.unscaledTime;
                waveBannerHideAt = waveBannerShownAt + 2.5f;
            }

            float rem = waveBannerHideAt - Time.unscaledTime;
            float alpha = 0f;
            if (rem > 0f)
            {
                float elapsed = Time.unscaledTime - waveBannerShownAt;
                alpha = Mathf.Min(Mathf.Clamp01(elapsed / WaveBannerFade), Mathf.Clamp01(rem / WaveBannerFade));
            }
            SetGroupAlpha(waveBannerGroup, alpha, false);
        }
    }

    private static void UpdateOverlay(CanvasGroup group, ref float current, float target, float dt)
    {
        if (group == null) return;
        current = Mathf.MoveTowards(current, target, dt / OverlayFade);
        SetGroupAlpha(group, current);
    }

    private static void DisableKeyboardFocus(params Button[] buttons)
    {
        foreach (Button button in buttons)
        {
            if (button != null) button.navigation = new Navigation { mode = Navigation.Mode.None };
        }
    }

    private static void SetGroupAlpha(CanvasGroup g, float a, bool blocksClicks = true)
    {
        if (g == null) return;
        g.alpha = a;
        g.blocksRaycasts = blocksClicks && a > 0.01f;
        g.interactable = blocksClicks && a > 0.01f;
    }

    private static void ApplyIcon(Image img, Texture2D tex)
    {
        if (img == null || tex == null) return;
        var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        img.sprite = sprite;
        img.preserveAspect = true;
        img.color = TextPrimary;
    }
}