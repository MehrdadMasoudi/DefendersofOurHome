public readonly struct GroupSpec
{
    public readonly EnemyKind Kind;
    public readonly int SizeMin;
    public readonly int SizeMax;
    public readonly int GroupsMin;
    public readonly int GroupsMax;
    public readonly float StartDelay;
    public readonly float MemberSpacing;
    public readonly float GroupGap;
    public readonly string RouteId;

    public GroupSpec(EnemyKind kind, int sizeMin, int sizeMax, int groupsMin, int groupsMax, float startDelay, float memberSpacing, float groupGap, string routeId)
    {
        Kind = kind;
        SizeMin = sizeMin;
        SizeMax = sizeMax;
        GroupsMin = groupsMin;
        GroupsMax = groupsMax;
        StartDelay = startDelay;
        MemberSpacing = memberSpacing;
        GroupGap = groupGap;
        RouteId = routeId ?? string.Empty;
    }
}
