using System;

public static class WaveRewards
{
    public static int WaveClearBonus(int wave)
    {
        return 25 + wave * 5;
    }

    public static int EarlyCallBonus(float remainingSeconds)
    {
        return (int)Math.Floor(Math.Max(0f, remainingSeconds) * 2f);
    }
}
