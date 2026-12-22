using System;
using System.Collections.Generic;

public static class EndlessWave
{
    public static List<GroupSpec> Build(int wave, Random random)
    {
        List<EnemyKind> kinds = WaveGenerator.Create(wave, random);
        List<KeyValuePair<EnemyKind, int>> counts = EnemyCounts.Summarize(kinds);
        List<GroupSpec> specs = new List<GroupSpec>();

        for (int i = 0; i < counts.Count; i++)
            AddKind(specs, counts[i].Key, counts[i].Value, i * 3f, wave);

        return specs;
    }

    private static void AddKind(List<GroupSpec> specs, EnemyKind kind, int count, float delay, int wave)
    {
        int size = GroupSize(kind);
        float gap = Math.Max(2.5f, 5f - wave * 0.05f);
        int fullGroups = count / size;
        int leftover = count % size;

        if (fullGroups > 0)
            specs.Add(new GroupSpec(kind, size, size, fullGroups, fullGroups, delay, Spacing(kind), gap, string.Empty));

        if (leftover > 0)
            specs.Add(new GroupSpec(kind, leftover, leftover, 1, 1, delay + fullGroups * gap, Spacing(kind), gap, string.Empty));
    }

    private static int GroupSize(EnemyKind kind)
    {
        switch (kind)
        {
            case EnemyKind.Runner: return 4;
            case EnemyKind.Flyer: return 2;
            case EnemyKind.Swarm: return 6;
            case EnemyKind.Tank: return 1;
            case EnemyKind.Boss: return 1;
            default: return 3;
        }
    }

    private static float Spacing(EnemyKind kind)
    {
        switch (kind)
        {
            case EnemyKind.Runner: return 0.35f;
            case EnemyKind.Flyer: return 0.6f;
            case EnemyKind.Swarm: return 0.15f;
            case EnemyKind.Tank: return 1f;
            case EnemyKind.Boss: return 1f;
            default: return 0.5f;
        }
    }
}
