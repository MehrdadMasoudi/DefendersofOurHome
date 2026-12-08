using System.Collections.Generic;

public readonly struct TargetCandidate
{
    public readonly float X;
    public readonly float Y;
    public readonly float Progress;
    public readonly bool IsFlying;

    public TargetCandidate(float x, float y, float progress, bool isFlying)
    {
        X = x;
        Y = y;
        Progress = progress;
        IsFlying = isFlying;
    }
}

public static class TargetSelector
{
    public static int SelectFirst(float towerX, float towerY, float range, bool canTargetAir, IReadOnlyList<TargetCandidate> candidates)
    {
        int best = -1;
        float bestProgress = float.MinValue;
        float rangeSquared = range * range;

        for (int i = 0; i < candidates.Count; i++)
        {
            TargetCandidate candidate = candidates[i];
            if (candidate.IsFlying && !canTargetAir) continue;
            if (SquaredDistance(towerX, towerY, candidate) > rangeSquared) continue;
            if (candidate.Progress <= bestProgress) continue;

            best = i;
            bestProgress = candidate.Progress;
        }

        return best;
    }

    private static float SquaredDistance(float x, float y, TargetCandidate candidate)
    {
        float dx = candidate.X - x;
        float dy = candidate.Y - y;
        return dx * dx + dy * dy;
    }
}
