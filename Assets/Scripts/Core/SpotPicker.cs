public static class SpotPicker
{
    public static int IndexOfNearest(float x, float y, float[] xs, float[] ys, float maxDistance)
    {
        int best = -1;
        float bestSquared = maxDistance * maxDistance;

        for (int i = 0; i < xs.Length; i++)
        {
            float dx = xs[i] - x;
            float dy = ys[i] - y;
            float squared = dx * dx + dy * dy;

            if (squared > bestSquared) continue;

            best = i;
            bestSquared = squared;
        }

        return best;
    }
}
