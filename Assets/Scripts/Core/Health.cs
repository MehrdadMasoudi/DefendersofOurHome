using System;

public class Health
{
    public float Max { get; }
    public float Current { get; private set; }
    public bool IsDead => Current <= 0f;

    public event Action Died;

    public Health(float max)
    {
        Max = max;
        Current = max;
    }

    public bool TakeDamage(float damage, float armor)
    {
        if (IsDead) return false;

        Current -= WaveScaling.DamageAfterArmor(damage, armor);
        if (Current > 0f) return false;

        Current = 0f;
        Died?.Invoke();
        return true;
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        Current = Math.Min(Max, Current + amount);
    }
}
