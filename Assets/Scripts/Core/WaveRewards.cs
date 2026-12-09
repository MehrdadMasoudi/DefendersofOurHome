using System;

public static class WaveRewards
{
    public static int WaveClearBonus(int wave)
    {
        return 50 + wave * 10;
    }

    public static int EarlyCallBonus(float remainingSeconds)
    {
        return (int)Math.Floor(Math.Max(0f, remainingSeconds) * 2f);
    }
}
