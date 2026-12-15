using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct EnemyTypeEntry
{
    public EnemyKind kind;
    public EnemyType type;
}

public class WaveManager : MonoBehaviour
{
    [SerializeField] private RouteSet routes;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private EnemyTypeEntry[] enemyTypes;
    [SerializeField] private float swarmGap = 0.15f;
    [SerializeField] private int seed;

    private readonly Dictionary<EnemyKind, EnemyType> typeByKind = new Dictionary<EnemyKind, EnemyType>();
    private readonly HashSet<EnemyKind> warned = new HashSet<EnemyKind>();
    private System.Random random;
    private List<EnemyKind> upcoming;
    private bool gameOver;

    public event Action<int> WaveStarted;

    public int CurrentWave { get; private set; }
    public int UpcomingWave => CurrentWave + 1;
    public IReadOnlyList<EnemyKind> Upcoming => upcoming;
    public float BreakRemaining { get; private set; }
    public bool IsInBreak { get; private set; }
    public int EarlyCallBonus => WaveRewards.EarlyCallBonus(BreakRemaining);

    private void Awake()
    {
        random = seed == 0 ? new System.Random() : new System.Random(seed);

        foreach (EnemyTypeEntry entry in enemyTypes)
            typeByKind[entry.kind] = entry.type;

        upcoming = WaveGenerator.Create(1, random);
    }

    private IEnumerator Start()
    {
        Economy economy = economyManager.Economy;
        economy.LivesDepleted += () => gameOver = true;

        while (!gameOver)
        {
            yield return WaitForNextWave();
            if (gameOver) yield break;

            List<EnemyKind> kinds = upcoming;
            CurrentWave++;
            upcoming = WaveGenerator.Create(CurrentWave + 1, random);
            WaveStarted?.Invoke(CurrentWave);

            yield return SpawnWave(kinds, CurrentWave);
            yield return new WaitUntil(() => gameOver || EnemyRegistry.Active.Count == 0);
            if (gameOver) yield break;

            economy.AddGold(WaveRewards.WaveClearBonus(CurrentWave));
        }
    }

    public void RequestEarlyCall()
    {
        if (!IsInBreak) return;

        economyManager.Economy.AddGold(EarlyCallBonus);
        BreakRemaining = 0f;
    }

    public void AddBonusEnemies(EnemyKind kind, int count)
    {
        for (int i = 0; i < count; i++)
            upcoming.Insert(random.Next(upcoming.Count + 1), kind);
    }

    private IEnumerator WaitForNextWave()
    {
        IsInBreak = true;
        BreakRemaining = WaveGenerator.WaveBreak;

        while (BreakRemaining > 0f && !gameOver)
        {
            BreakRemaining -= Time.deltaTime;
            yield return null;
        }

        BreakRemaining = 0f;
        IsInBreak = false;
    }

    private IEnumerator SpawnWave(List<EnemyKind> kinds, int wave)
    {
        float interval = WaveGenerator.SpawnInterval(wave);

        foreach (EnemyKind kind in kinds)
        {
            if (gameOver) yield break;

            Spawn(kind, wave);
            yield return new WaitForSeconds(kind == EnemyKind.Swarm ? swarmGap : interval);
        }
    }

    private void Spawn(EnemyKind kind, int wave)
    {
        if (!typeByKind.TryGetValue(kind, out EnemyType type) || type == null)
        {
            WarnOnce("No enemy type assigned for " + kind + ", skipping it.", kind);
            return;
        }

        Route route = routes.Pick(random);
        if (route == null)
        {
            Debug.LogWarning("No open route to spawn on.");
            return;
        }

        Enemy enemy = Instantiate(type.prefab);
        enemy.Initialize(type, wave, route.Path, economyManager.Economy);
    }

    private void WarnOnce(string message, EnemyKind kind)
    {
        if (!warned.Add(kind)) return;
        Debug.LogWarning(message);
    }
}
