using System;
using System.Collections.Generic;

public enum EnemyKind { Grunt, Runner, Tank, Flyer, Swarm, Boss }

public static class WaveGenerator
{
    public const float WaveBreak = 5f;

    public static int EnemyCount(int wave)
    {
        return 5 + (int)Math.Floor(wave * 0.6);
    }

    public static float SpawnInterval(int wave)
    {
        return Math.Max(0.4f, 1.2f - wave * 0.02f);
    }

    public static List<EnemyKind> Create(int wave, System.Random random)
    {
        int total = EnemyCount(wave);
        List<KeyValuePair<EnemyKind, int>> mix = MixFor(wave);
        int[] counts = new int[mix.Count];

        for (int i = 0; i < mix.Count; i++)
            counts[i] = Math.Max(1, (int)Math.Round(total * mix[i].Value / 100.0, MidpointRounding.AwayFromZero));

        FixTotal(counts, total);

        List<EnemyKind> kinds = new List<EnemyKind>();
        for (int i = 0; i < mix.Count; i++)
        {
            for (int n = 0; n < counts[i]; n++) kinds.Add(mix[i].Key);
        }

        Shuffle(kinds, random);
        return kinds;
    }

    private static List<KeyValuePair<EnemyKind, int>> MixFor(int wave)
    {
        if (wave >= 10) return Mix(Share(EnemyKind.Swarm, 60), Share(EnemyKind.Grunt, 20), Share(EnemyKind.Runner, 10), Share(EnemyKind.Tank, 5), Share(EnemyKind.Flyer, 5));
        if (wave >= 8) return Mix(Share(EnemyKind.Grunt, 30), Share(EnemyKind.Runner, 25), Share(EnemyKind.Tank, 20), Share(EnemyKind.Flyer, 25));
        if (wave >= 5) return Mix(Share(EnemyKind.Grunt, 45), Share(EnemyKind.Runner, 25), Share(EnemyKind.Tank, 30));
        if (wave >= 3) return Mix(Share(EnemyKind.Grunt, 70), Share(EnemyKind.Runner, 30));
        return Mix(Share(EnemyKind.Grunt, 100));
    }

    private static KeyValuePair<EnemyKind, int> Share(EnemyKind kind, int percent)
    {
        return new KeyValuePair<EnemyKind, int>(kind, percent);
    }

    private static List<KeyValuePair<EnemyKind, int>> Mix(params KeyValuePair<EnemyKind, int>[] shares)
    {
        return new List<KeyValuePair<EnemyKind, int>>(shares);
    }

    private static void FixTotal(int[] counts, int total)
    {
        int sum = 0;
        foreach (int count in counts) sum += count;

        while (sum != total)
        {
            int largest = IndexOfLargest(counts);

            if (sum > total)
            {
                if (counts[largest] <= 1) return;
                counts[largest]--;
                sum--;
            }
            else
            {
                counts[largest]++;
                sum++;
            }
        }
    }

    private static int IndexOfLargest(int[] counts)
    {
        int largest = 0;
        for (int i = 1; i < counts.Length; i++)
        {
            if (counts[i] > counts[largest]) largest = i;
        }
        return largest;
    }

    private static void Shuffle(List<EnemyKind> kinds, System.Random random)
    {
        for (int i = kinds.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            EnemyKind temp = kinds[i];
            kinds[i] = kinds[j];
            kinds[j] = temp;
        }
    }
}
