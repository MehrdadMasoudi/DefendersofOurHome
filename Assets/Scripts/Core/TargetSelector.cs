using System.Collections.Generic;

public readonly struct TargetCandidate
{
    public readonly float X;
    public readonly float Y;
    public readonly float Progress;
    public readonly bool IsFlying;
    public readonly float Health;

    public TargetCandidate(float x, float y, float progress, bool isFlying, float health = 0f)
    {
        X = x;
        Y = y;
        Progress = progress;
        IsFlying = isFlying;
        Health = health;
    }
}

public static class TargetSelector
{
    public static int SelectFirst(float towerX, float towerY, float range, bool canTargetAir, IReadOnlyList<TargetCandidate> candidates)
    {
        return Select(TargetingMode.First, towerX, towerY, range, canTargetAir, candidates);
    }

    public static int Select(TargetingMode mode, float towerX, float towerY, float range, bool canTargetAir, IReadOnlyList<TargetCandidate> candidates)
    {
        int best = -1;
        float bestScore = float.NegativeInfinity;
        float rangeSquared = range * range;

        for (int i = 0; i < candidates.Count; i++)
        {
            TargetCandidate candidate = candidates[i];
            if (candidate.IsFlying && !canTargetAir) continue;

            float distanceSquared = SquaredDistance(towerX, towerY, candidate);
            if (distanceSquared > rangeSquared) continue;

            float score = Score(mode, candidate, distanceSquared);
            if (score <= bestScore) continue;

            best = i;
            bestScore = score;
        }

        return best;
    }

    private static float Score(TargetingMode mode, TargetCandidate candidate, float distanceSquared)
    {
        switch (mode)
        {
            case TargetingMode.Last: return -candidate.Progress;
            case TargetingMode.Strongest: return candidate.Health;
            case TargetingMode.Nearest: return -distanceSquared;
            default: return candidate.Progress;
        }
    }

    private static float SquaredDistance(float x, float y, TargetCandidate candidate)
    {
        float dx = candidate.X - x;
        float dy = candidate.Y - y;
        return dx * dx + dy * dy;
    }
}
