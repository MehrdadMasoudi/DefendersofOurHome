using System;
using System.Collections.Generic;
using System.Linq;

public static class SpawnScheduler
{
    public static List<SpawnEntry> Build(IReadOnlyList<GroupSpec> specs, Random random)
    {
        List<SpawnEntry> entries = new List<SpawnEntry>();

        foreach (GroupSpec spec in specs)
            AddGroups(entries, spec, random);

        return entries.OrderBy(entry => entry.Time).ToList();
    }

    public static bool UsesRoute(IReadOnlyList<SpawnEntry> entries, string routeId)
    {
        foreach (SpawnEntry entry in entries)
        {
            if (entry.RouteId.Length == 0 || string.Equals(entry.RouteId, routeId, StringComparison.OrdinalIgnoreCase)) return true;
        }

        return false;
    }

    private static void AddGroups(List<SpawnEntry> entries, GroupSpec spec, Random random)
    {
        int groups = Between(random, spec.GroupsMin, spec.GroupsMax);

        for (int g = 0; g < groups; g++)
        {
            int size = Between(random, spec.SizeMin, spec.SizeMax);
            float groupStart = spec.StartDelay + g * spec.GroupGap;

            for (int m = 0; m < size; m++)
                entries.Add(new SpawnEntry(groupStart + m * spec.MemberSpacing, spec.Kind, spec.RouteId));
        }
    }

    private static int Between(Random random, int min, int max)
    {
        int low = Math.Max(0, Math.Min(min, max));
        int high = Math.Max(low, Math.Max(min, max));
        return random.Next(low, high + 1);
    }
}
