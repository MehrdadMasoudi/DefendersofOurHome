using System.Collections.Generic;

public class CounterTable
{
    private readonly Dictionary<long, float> multipliers = new Dictionary<long, float>();

    public void Set(DamageType type, EnemyKind kind, float multiplier)
    {
        multipliers[Key(type, kind)] = multiplier;
    }

    public float Multiplier(DamageType type, EnemyKind kind)
    {
        return multipliers.TryGetValue(Key(type, kind), out float value) ? value : 1f;
    }

    private static long Key(DamageType type, EnemyKind kind)
    {
        return ((long)type << 8) | (long)kind;
    }
}
