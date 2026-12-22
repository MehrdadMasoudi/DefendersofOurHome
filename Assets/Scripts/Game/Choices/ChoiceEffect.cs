using System;

public enum ChoiceEffectKind
{
    GainGold,
    LoseGold,
    GainLives,
    LoseLives,
    DestroyTower,
    CurseTowers,
    RemoveSpot,
    DamageBoost,
    GoldBoost,
    BonusEnemies,
    GambleGold
}

[Serializable]
public class ChoiceEffect
{
    public ChoiceEffectKind kind;
    public float amount;
    public int count = 1;
    public float seconds = 15f;
    public DamageType damageType;
    public EnemyKind enemyKind = EnemyKind.Swarm;

    public string Describe()
    {
        switch (kind)
        {
            case ChoiceEffectKind.GainGold: return "+" + (int)amount + " gold";
            case ChoiceEffectKind.LoseGold: return "Lose " + (int)amount + " gold";
            case ChoiceEffectKind.GainLives: return "+" + (int)amount + " lives";
            case ChoiceEffectKind.LoseLives: return "Lose " + (int)amount + " lives";
            case ChoiceEffectKind.DestroyTower: return count == 1 ? "A random tower is destroyed" : count + " random towers are destroyed";
            case ChoiceEffectKind.CurseTowers: return count + (count == 1 ? " tower is" : " towers are") + " cursed for " + (int)seconds + "s";
            case ChoiceEffectKind.RemoveSpot: return count == 1 ? "A build spot is removed" : count + " build spots are removed";
            case ChoiceEffectKind.DamageBoost: return "+" + (int)amount + "% " + damageType + " damage";
            case ChoiceEffectKind.GoldBoost: return "+" + (int)amount + "% gold from kills";
            case ChoiceEffectKind.BonusEnemies: return "+" + count + " " + enemyKind + " in the next wave";
            case ChoiceEffectKind.GambleGold: return (int)(amount * 100f) + "% chance to double your gold, otherwise lose half";
            default: return string.Empty;
        }
    }
}
