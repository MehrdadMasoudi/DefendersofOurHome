using System.Collections.Generic;
using UnityEngine;

public static class EnemyRegistry
{
    private static readonly List<Enemy> active = new List<Enemy>();

    public static IReadOnlyList<Enemy> Active => active;

    public static void Add(Enemy enemy)
    {
        active.Add(enemy);
    }

    public static void Remove(Enemy enemy)
    {
        active.Remove(enemy);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        active.Clear();
    }
}
