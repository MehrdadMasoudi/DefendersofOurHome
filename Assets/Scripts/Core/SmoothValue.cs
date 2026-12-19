using System;

public static class SmoothValue
{
    public static float Step(float current, float target, float deltaSeconds, float speed)
    {
        float blend = 1f - (float)Math.Exp(-speed * deltaSeconds);
        float next = current + (target - current) * blend;

        return Math.Abs(target - next) < 0.01f ? target : next;
    }
}
