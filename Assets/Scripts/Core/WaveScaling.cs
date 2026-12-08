using System;

public static class WaveScaling
{
    public static float EnemyHp(float baseHp, int wave)
    {
        float hp = baseHp * (1f + 0.15f * (wave - 1));
        if (wave > 15) hp *= (float)Math.Pow(1.05, wave - 15);
        return hp;
    }

    public static int EnemyReward(int baseReward, int wave)
    {
        return baseReward + (int)Math.Floor(wave * 0.5);
    }

    public static float DamageAfterArmor(float damage, float armor)
    {
        return Math.Max(1f, damage - armor);
    }
}
