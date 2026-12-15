using System;
using System.Collections.Generic;

public static class RouteChooser
{
    public static int Pick(IReadOnlyList<float> weights, IReadOnlyList<bool> open, Random random)
    {
        double total = 0.0;

        for (int i = 0; i < weights.Count; i++)
        {
            if (open[i]) total += weights[i];
        }

        if (total <= 0.0) return -1;

        double roll = random.NextDouble() * total;

        for (int i = 0; i < weights.Count; i++)
        {
            if (!open[i]) continue;

            roll -= weights[i];
            if (roll < 0.0) return i;
        }

        for (int i = weights.Count - 1; i >= 0; i--)
        {
            if (open[i]) return i;
        }

        return -1;
    }
}
