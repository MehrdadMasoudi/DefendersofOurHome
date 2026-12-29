using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private const float ShakeMagnitude = 0.1f;
    private const float ShakeDuration = 0.15f;

    private Enemy target;
    private AttackProfile profile;
    private float damage;
    private Vector3 aimPoint;

    public void Launch(Enemy newTarget, float newDamage, AttackProfile attackProfile)
    {
        target = newTarget;
        damage = newDamage;
        profile = attackProfile;
        aimPoint = target.transform.position;
    }

    private void Update()
    {
        if (target != null) aimPoint = target.transform.position;

        FaceAim();
        transform.position = Vector3.MoveTowards(transform.position, aimPoint, profile.Speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, aimPoint) > 0.01f) return;

        Hit();
    }

    private void FaceAim()
    {
        Vector3 direction = aimPoint - transform.position;
        if (direction.sqrMagnitude > 0.0001f) transform.right = direction;
    }

    private void Hit()
    {
        if (profile.SplashRadius > 0f) HitArea();
        else HitTarget();

        Destroy(gameObject);
    }

    private void HitTarget()
    {
        FeelEvents.RaiseProjectileImpact(transform.position);

        if (target != null) Affect(target, damage);
    }

    private void HitArea()
    {
        IReadOnlyList<Enemy> enemies = EnemyRegistry.Active;

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            if (!SplashMath.CanHit(enemy.IsFlying, profile.HitsAir)) continue;

            Vector3 position = enemy.transform.position;

            if (!SplashMath.IsWithin(aimPoint.x, aimPoint.y, position.x, position.y, profile.SplashRadius)) continue;

            Affect(enemy, SplashMath.Damage(damage, enemy == target));
        }

        FeelEvents.RaiseExplosion(aimPoint, profile.SplashRadius);

        if (CameraShake.Instance != null) CameraShake.Instance.Shake(ShakeMagnitude, ShakeDuration);
    }

    private void Affect(Enemy enemy, float amount)
    {
        if (amount > 0f)
        {
            float scaled = amount * Counters.Table.Multiplier(profile.DamageType, enemy.Kind);
            enemy.TakeDamage(scaled, profile.IgnoresArmor);
        }

        if (profile.SlowFraction > 0f && profile.SlowDuration > 0f)
            enemy.ApplySlow(profile.SlowFraction, profile.SlowDuration);
    }
}
