using System;

public static class TowerStats
{
    public static int UpgradeCost(int baseCost, int level)
    {
        return (int)Math.Round(baseCost * Math.Pow(1.6, level), MidpointRounding.AwayFromZero);
    }

    public static float Damage(float baseDamage, int level)
    {
        return baseDamage * (float)Math.Pow(1.25, level - 1);
    }

    public static float Range(float baseRange, int level)
    {
        return baseRange * (float)Math.Pow(1.05, level - 1);
    }

    public static float FireRate(float baseFireRate, int level)
    {
        return baseFireRate * (float)Math.Pow(1.1, level - 1);
    }

    public static int SellRefund(int totalInvested)
    {
        return totalInvested * 70 / 100;
    }
}
