using System;
using System.Collections.Generic;

public static class WeightedPicker
{
    public static int Pick(IReadOnlyList<float> weights, IReadOnlyList<bool> eligible, Random random)
    {
        double total = 0.0;

        for (int i = 0; i < weights.Count; i++)
        {
            if (eligible[i]) total += weights[i];
        }

        if (total <= 0.0) return -1;

        double roll = random.NextDouble() * total;

        for (int i = 0; i < weights.Count; i++)
        {
            if (!eligible[i]) continue;

            roll -= weights[i];
            if (roll < 0.0) return i;
        }

        for (int i = weights.Count - 1; i >= 0; i--)
        {
            if (eligible[i]) return i;
        }

        return -1;
    }
}
