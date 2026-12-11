using System;

public class SlowEffect
{
    public const float MaxSlow = 0.5f;

    private float strength;
    private float remaining;

    public float Multiplier => remaining > 0f ? 1f - strength : 1f;

    public void Apply(float slowFraction, float duration)
    {
        float current = remaining > 0f ? strength : 0f;
        strength = Math.Min(MaxSlow, Math.Max(current, slowFraction));
        remaining = Math.Max(remaining, duration);
    }

    public void Tick(float deltaSeconds)
    {
        remaining = Math.Max(0f, remaining - deltaSeconds);
    }
}
