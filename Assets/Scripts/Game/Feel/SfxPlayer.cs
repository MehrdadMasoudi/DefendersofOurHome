using System.Collections.Generic;
using UnityEngine;

public class SfxPlayer : MonoBehaviour
{
    private const int VoiceCount = 8;
    private const float MinInterval = 0.04f;

    [SerializeField] private WaveManager waveManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
    [SerializeField] private float pitchVariation = 0.08f;

    [Header("Music")]
    [SerializeField] private AudioClip themeMusic;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;

    [Header("Towers (fire clips are indexed by damage type)")]
    [SerializeField] private AudioClip[] fireByDamageType;
    [SerializeField] private AudioClip built;
    [SerializeField] private AudioClip upgraded;
    [SerializeField] private AudioClip sold;

    [Header("Combat")]
    [SerializeField] private AudioClip impact;
    [SerializeField] private AudioClip explosion;
    [SerializeField] private AudioClip enemyDied;
    [SerializeField] private AudioClip leaked;

    [Header("Flow")]
    [SerializeField] private AudioClip waveStarted;
    [SerializeField] private AudioClip gameOver;

    private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();
    private AudioSource[] voices;
    private AudioSource musicSource;
    private Economy economy;
    private int nextVoice;

    private void Awake()
    {
        voices = new AudioSource[VoiceCount];

        for (int i = 0; i < VoiceCount; i++)
        {
            GameObject go = new GameObject("Voice" + i);
            go.transform.SetParent(transform, false);

            voices[i] = go.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
            voices[i].spatialBlend = 0f;
        }

        GameObject musicGo = new GameObject("Music");
        musicGo.transform.SetParent(transform, false);

        musicSource = musicGo.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        if (themeMusic != null)
        {
            musicSource.clip = themeMusic;
            musicSource.Play();
        }
    }

    private void OnEnable()
    {
        FeelEvents.TowerFired += OnFired;
        FeelEvents.TowerBuilt += OnBuilt;
        FeelEvents.TowerUpgraded += OnUpgraded;
        FeelEvents.TowerSold += OnSold;
        FeelEvents.ProjectileImpact += OnImpact;
        FeelEvents.Explosion += OnExplosion;
        FeelEvents.EnemyLeaked += OnLeaked;
        Enemy.Died += OnEnemyDied;

        if (waveManager != null) waveManager.WaveStarted += OnWaveStarted;
    }

    private void OnDisable()
    {
        FeelEvents.TowerFired -= OnFired;
        FeelEvents.TowerBuilt -= OnBuilt;
        FeelEvents.TowerUpgraded -= OnUpgraded;
        FeelEvents.TowerSold -= OnSold;
        FeelEvents.ProjectileImpact -= OnImpact;
        FeelEvents.Explosion -= OnExplosion;
        FeelEvents.EnemyLeaked -= OnLeaked;
        Enemy.Died -= OnEnemyDied;

        if (waveManager != null) waveManager.WaveStarted -= OnWaveStarted;
    }

    private void Start()
    {
        economy = economyManager.Economy;
        economy.LivesDepleted += OnGameOver;
    }

    private void OnDestroy()
    {
        if (economy != null) economy.LivesDepleted -= OnGameOver;
    }

    private void OnFired(Tower tower)
    {
        int index = (int)tower.Type.damageType;

        if (fireByDamageType != null && index < fireByDamageType.Length)
            Play(fireByDamageType[index], 0.6f);
    }

    private void OnBuilt(Tower tower) { Play(built, 1f); }
    private void OnUpgraded(Tower tower) { Play(upgraded, 1f); }
    private void OnSold(Vector3 position) { Play(sold, 1f); }
    private void OnImpact(Vector3 position) { Play(impact, 0.5f); }
    private void OnExplosion(Vector3 position, float radius) { Play(explosion, 1f); }
    private void OnEnemyDied(Vector3 position) { Play(enemyDied, 0.8f); }
    private void OnLeaked(Vector3 position, int lives) { Play(leaked, 1f); }
    private void OnWaveStarted(int wave) { Play(waveStarted, 1f); }
    private void OnGameOver() { Play(gameOver, 1f); }

    private void Play(AudioClip clip, float volumeScale)
    {
        if (clip == null) return;
        if (lastPlayed.TryGetValue(clip, out float last) && Time.unscaledTime - last < MinInterval) return;

        lastPlayed[clip] = Time.unscaledTime;

        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;

        voice.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        voice.PlayOneShot(clip, volume * volumeScale);
    }
}