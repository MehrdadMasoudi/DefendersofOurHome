using System;

public static class ChoiceScheduler
{
    public const int MinGap = 4;
    public const int MaxGap = 6;

    public static int NextEventWave(int fromWave, Random random)
    {
        return fromWave + random.Next(MinGap, MaxGap + 1);
    }
}
