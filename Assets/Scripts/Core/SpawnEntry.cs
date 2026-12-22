public readonly struct SpawnEntry
{
    public readonly float Time;
    public readonly EnemyKind Kind;
    public readonly string RouteId;

    public SpawnEntry(float time, EnemyKind kind, string routeId)
    {
        Time = time;
        Kind = kind;
        RouteId = routeId ?? string.Empty;
    }
}
