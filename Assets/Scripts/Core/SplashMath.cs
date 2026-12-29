public static class SplashMath
{
    public static float Damage(float damage, bool isPrimary)
    {
        return isPrimary ? damage : damage * 0.5f;
    }

    public static bool CanHit(bool isFlying, bool canHitAir)
    {
        return canHitAir || !isFlying;
    }

    public static bool IsWithin(float centerX, float centerY, float x, float y, float radius)
    {
        float dx = x - centerX;
        float dy = y - centerY;
        return dx * dx + dy * dy <= radius * radius;
    }
}
