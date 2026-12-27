using System;

public static class WaveScaling
{
    public static float EnemyHp(float baseHp, int wave)
    {
        float hp = baseHp * (1f + 0.10f * (wave - 1));
        if (wave > 20) hp *= (float)Math.Pow(1.02, wave - 20);
        return hp;
    }

    public static int EnemyReward(int baseReward, int wave)
    {
        return Math.Max(1, (int)Math.Round(baseReward * (1f + 0.03f * (wave - 1)), MidpointRounding.AwayFromZero));
    }

    public static float DamageAfterArmor(float damage, float armor)
    {
        return Math.Max(1f, damage - armor);
    }
}
