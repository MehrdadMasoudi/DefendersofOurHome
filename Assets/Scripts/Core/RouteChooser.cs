using System;
using System.Collections.Generic;

public static class RouteChooser
{
    public static int Pick(IReadOnlyList<float> weights, IReadOnlyList<bool> open, Random random)
    {
        return WeightedPicker.Pick(weights, open, random);
    }
}
