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
    [SerializeField] private WaveSet waveSet;
    [SerializeField] private EnemyTypeEntry[] enemyTypes;
    [SerializeField] private int seed;

    private readonly Dictionary<EnemyKind, EnemyType> typeByKind = new Dictionary<EnemyKind, EnemyType>();
    private readonly HashSet<EnemyKind> warned = new HashSet<EnemyKind>();
    private System.Random random;
    private List<SpawnEntry> upcomingPlan;
    private List<KeyValuePair<EnemyKind, int>> upcomingCounts;
    private int pendingSpawns;
    private bool gameOver;

    public event Action<int> WaveStarted;
    public event Action<int> WaveCleared;

    public int CurrentWave { get; private set; }
    public string CurrentTitle { get; private set; } = string.Empty;
    public float BreakRemaining { get; private set; }
    public bool IsInBreak { get; private set; }
    public bool IsWaveRunning { get; private set; }
    public bool Holding { get; private set; }

    public int UpcomingWave => CurrentWave + 1;
    public string UpcomingTitle => TitleFor(UpcomingWave);
    public IReadOnlyList<KeyValuePair<EnemyKind, int>> UpcomingCounts => upcomingCounts;
    public int RemainingEnemies => EnemyRegistry.Active.Count + pendingSpawns;
    public int EarlyCallBonus => WaveRewards.EarlyCallBonus(BreakRemaining);

    private void Awake()
    {
        random = seed == 0 ? new System.Random() : new System.Random(seed);

        foreach (EnemyTypeEntry entry in enemyTypes)
            typeByKind[entry.kind] = entry.type;

        PrepareUpcoming(1);
    }

    private IEnumerator Start()
    {
        Economy economy = economyManager.Economy;
        economy.LivesDepleted += () => gameOver = true;

        while (!gameOver)
        {
            yield return WaitForNextWave();
            if (gameOver) yield break;

            List<SpawnEntry> plan = upcomingPlan;
            CurrentWave++;
            CurrentTitle = TitleFor(CurrentWave);
            PrepareUpcoming(CurrentWave + 1);

            pendingSpawns = plan.Count;
            IsWaveRunning = true;
            WaveStarted?.Invoke(CurrentWave);

            yield return SpawnWave(plan, CurrentWave);
            yield return new WaitUntil(() => gameOver || RemainingEnemies == 0);

            IsWaveRunning = false;
            if (gameOver) yield break;

            economy.AddGold(ClearBonus(CurrentWave));
            WaveCleared?.Invoke(CurrentWave);
        }
    }

    public void SetHold(bool value)
    {
        Holding = value;
    }

    public void RequestEarlyCall()
    {
        if (!IsInBreak || Holding || MainMenu.IsOpen) return;

        economyManager.Economy.AddGold(EarlyCallBonus);
        BreakRemaining = 0f;
    }

    public void AddBonusEnemies(EnemyKind kind, int count)
    {
        float last = upcomingPlan.Count > 0 ? upcomingPlan[upcomingPlan.Count - 1].Time : 0f;

        for (int i = 0; i < count; i++)
            upcomingPlan.Add(new SpawnEntry((float)(random.NextDouble() * last), kind, string.Empty));

        upcomingPlan.Sort((a, b) => a.Time.CompareTo(b.Time));
        upcomingCounts = Summarize(upcomingPlan);
    }

    public bool UpcomingUsesRoute(string routeId)
    {
        return routes.IsOpen(routeId) && SpawnScheduler.UsesRoute(upcomingPlan, routeId);
    }

    private IEnumerator WaitForNextWave()
    {
        IsInBreak = true;
        BreakRemaining = WaveGenerator.WaveBreak;

        while ((BreakRemaining > 0f || Holding) && !gameOver)
        {
            if (!Holding) BreakRemaining -= Time.deltaTime;
            yield return null;
        }

        BreakRemaining = 0f;
        IsInBreak = false;
    }

    private IEnumerator SpawnWave(List<SpawnEntry> plan, int wave)
    {
        float elapsed = 0f;

        foreach (SpawnEntry entry in plan)
        {
            if (gameOver) yield break;

            float wait = entry.Time - elapsed;
            if (wait > 0f)
            {
                yield return new WaitForSeconds(wait);
                elapsed = entry.Time;
            }

            Spawn(entry, wave);
            pendingSpawns--;
        }
    }

    private void Spawn(SpawnEntry entry, int wave)
    {
        if (!typeByKind.TryGetValue(entry.Kind, out EnemyType type) || type == null)
        {
            WarnOnce(entry.Kind);
            return;
        }

        Route route = routes.Pick(entry.RouteId, random);
        if (route == null)
        {
            Debug.LogWarning("No open route to spawn on.");
            return;
        }

        type = RollVariant(type, wave);
        Enemy enemy = Instantiate(type.prefab);
        enemy.Initialize(type, wave, route.Path, economyManager.Economy);
    }

    private EnemyType RollVariant(EnemyType type, int wave)
    {
        bool unlocked = type.variant != null && wave >= type.variantFromWave;
        return unlocked && random.NextDouble() < type.variantChance ? type.variant : type;
    }

    private void PrepareUpcoming(int wave)
    {
        List<GroupSpec> specs = AuthoredSpecs(wave) ?? EndlessWave.Build(wave, random);

        upcomingPlan = SpawnScheduler.Build(specs, random);
        upcomingCounts = Summarize(upcomingPlan);
    }

    private List<GroupSpec> AuthoredSpecs(int wave)
    {
        WaveEntry entry = EntryFor(wave);
        if (entry == null || entry.groups == null) return null;

        List<GroupSpec> specs = new List<GroupSpec>();

        foreach (WaveGroup group in entry.groups)
            specs.Add(group.ToSpec());

        return specs;
    }

    private WaveEntry EntryFor(int wave)
    {
        if (waveSet == null || waveSet.waves == null || waveSet.waves.Length == 0) return null;
        if (wave <= waveSet.waves.Length) return waveSet.waves[wave - 1];

        return waveSet.endlessAfter ? null : waveSet.waves[waveSet.waves.Length - 1];
    }

    private string TitleFor(int wave)
    {
        WaveEntry entry = EntryFor(wave);
        return entry == null || entry.title == null ? string.Empty : entry.title;
    }

    private int ClearBonus(int wave)
    {
        WaveEntry entry = EntryFor(wave);
        return entry != null && entry.clearBonus >= 0 ? entry.clearBonus : WaveRewards.WaveClearBonus(wave);
    }

    private static List<KeyValuePair<EnemyKind, int>> Summarize(List<SpawnEntry> plan)
    {
        List<EnemyKind> kinds = new List<EnemyKind>(plan.Count);

        foreach (SpawnEntry entry in plan)
            kinds.Add(entry.Kind);

        return EnemyCounts.Summarize(kinds);
    }

    private void WarnOnce(EnemyKind kind)
    {
        if (!warned.Add(kind)) return;
        Debug.LogWarning("No enemy type assigned for " + kind + ", skipping it.");
    }
}
