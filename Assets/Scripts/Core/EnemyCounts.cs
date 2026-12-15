using System;
using System.Collections.Generic;

public static class EnemyCounts
{
    public static List<KeyValuePair<EnemyKind, int>> Summarize(IReadOnlyList<EnemyKind> kinds)
    {
        int[] counts = new int[Enum.GetValues(typeof(EnemyKind)).Length];

        foreach (EnemyKind kind in kinds) counts[(int)kind]++;

        List<KeyValuePair<EnemyKind, int>> summary = new List<KeyValuePair<EnemyKind, int>>();

        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] > 0) summary.Add(new KeyValuePair<EnemyKind, int>((EnemyKind)i, counts[i]));
        }

        return summary;
    }
}
