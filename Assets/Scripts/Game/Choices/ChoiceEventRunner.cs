using UnityEngine;

public class ChoiceEventRunner : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private ChoicePanel panel;
    [SerializeField] private ChoiceEvent[] events;
    [SerializeField] private int seed;

    private System.Random random;
    private int nextEventWave;

    private void Awake()
    {
        random = seed == 0 ? new System.Random() : new System.Random(seed);
        nextEventWave = ChoiceScheduler.NextEventWave(0, random);
    }

    private void OnEnable()
    {
        waveManager.WaveCleared += OnWaveCleared;
    }

    private void OnDisable()
    {
        waveManager.WaveCleared -= OnWaveCleared;
    }

    public void TriggerNow()
    {
        Offer(waveManager.CurrentWave);
    }

    private void OnWaveCleared(int wave)
    {
        if (wave < nextEventWave) return;

        nextEventWave = ChoiceScheduler.NextEventWave(wave, random);
        Offer(wave);
    }

    private void Offer(int wave)
    {
        if (panel.IsOpen) return;

        ChoiceEvent choice = Pick(wave);
        if (choice == null) return;

        waveManager.SetHold(true);
        panel.Open(choice, OnChosen);
    }

    private ChoiceEvent Pick(int wave)
    {
        if (events == null || events.Length == 0) return null;

        float[] weights = new float[events.Length];
        bool[] eligible = new bool[events.Length];

        for (int i = 0; i < events.Length; i++)
        {
            weights[i] = events[i].weight;
            eligible[i] = IsEligible(events[i], wave);
        }

        int index = WeightedPicker.Pick(weights, eligible, random);
        return index < 0 ? null : events[index];
    }

    private bool IsEligible(ChoiceEvent choice, int wave)
    {
        return wave >= choice.minWave
            && buildManager.TowerCount >= choice.minTowers
            && buildManager.EmptySpotCount >= choice.minEmptySpots
            && economyManager.Economy.Gold >= choice.minGold;
    }

    private void OnChosen(ChoiceOption option)
    {
        Announcements.Show(option.label);

        if (option.effects != null)
        {
            foreach (ChoiceEffect effect in option.effects)
                Apply(effect);
        }

        waveManager.SetHold(false);
    }

    private void Apply(ChoiceEffect effect)
    {
        Economy economy = economyManager.Economy;

        switch (effect.kind)
        {
            case ChoiceEffectKind.GainGold:
                economy.AddGold(Mathf.RoundToInt(effect.amount));
                break;
            case ChoiceEffectKind.LoseGold:
                economy.SpendUpTo(Mathf.RoundToInt(effect.amount));
                break;
            case ChoiceEffectKind.GainLives:
                economy.AddLives(Mathf.RoundToInt(effect.amount));
                break;
            case ChoiceEffectKind.LoseLives:
                economy.LoseLives(Mathf.RoundToInt(effect.amount));
                break;
            case ChoiceEffectKind.DestroyTower:
                buildManager.DestroyTowers(effect.count, string.Empty);
                break;
            case ChoiceEffectKind.CurseTowers:
                buildManager.CurseTowers(effect.count, effect.seconds);
                break;
            case ChoiceEffectKind.RemoveSpot:
                buildManager.DisableSpots(effect.count);
                break;
            case ChoiceEffectKind.DamageBoost:
                Modifiers.Current.AddDamageBonus(effect.damageType, effect.amount / 100f);
                break;
            case ChoiceEffectKind.GoldBoost:
                Modifiers.Current.AddGoldBonus(effect.amount / 100f);
                break;
            case ChoiceEffectKind.BonusEnemies:
                waveManager.AddBonusEnemies(effect.enemyKind, effect.count);
                break;
            case ChoiceEffectKind.GambleGold:
                Gamble(effect.amount);
                break;
        }
    }

    private void Gamble(float winChance)
    {
        Economy economy = economyManager.Economy;

        if (random.NextDouble() < winChance)
        {
            economy.AddGold(economy.Gold);
            Announcements.Show("The dice favor you! Your gold doubles.");
        }
        else
        {
            economy.SpendUpTo(economy.Gold / 2);
            Announcements.Show("Bad luck. You lose half your gold.");
        }
    }
}
