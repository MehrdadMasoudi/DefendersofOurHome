using System;

public static class Easing
{
    public static float OutCubic(float t)
    {
        float inverse = 1f - Clamp(t);
        return 1f - inverse * inverse * inverse;
    }

    public static float OutBack(float t)
    {
        const float overshoot = 1.70158f;
        float x = Clamp(t) - 1f;
        return 1f + x * x * ((overshoot + 1f) * x + overshoot);
    }

    private static float Clamp(float t)
    {
        return Math.Max(0f, Math.Min(1f, t));
    }
}
