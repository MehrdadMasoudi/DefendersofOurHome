using System;
using System.Collections.Generic;

public class RunModifiers
{
    private readonly Dictionary<DamageType, float> damageBonus = new Dictionary<DamageType, float>();
    private float goldBonus;

    public float GoldMultiplier => 1f + goldBonus;

    public float DamageMultiplier(DamageType type)
    {
        return 1f + (damageBonus.TryGetValue(type, out float bonus) ? bonus : 0f);
    }

    public void AddDamageBonus(DamageType type, float fraction)
    {
        damageBonus[type] = (damageBonus.TryGetValue(type, out float current) ? current : 0f) + fraction;
    }

    public void AddGoldBonus(float fraction)
    {
        goldBonus += fraction;
    }

    public int ScaleGold(int amount)
    {
        return (int)Math.Round(amount * GoldMultiplier, MidpointRounding.AwayFromZero);
    }
}
