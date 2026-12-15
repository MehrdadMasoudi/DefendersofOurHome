using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Enemy target;
    private TowerType type;
    private float damage;
    private Vector3 aimPoint;

    public void Launch(Enemy newTarget, float newDamage, TowerType towerType)
    {
        target = newTarget;
        damage = newDamage;
        type = towerType;
        aimPoint = target.transform.position;
    }

    private void Update()
    {
        if (target != null) aimPoint = target.transform.position;

        transform.position = Vector3.MoveTowards(transform.position, aimPoint, type.projectileSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, aimPoint) > 0.01f) return;

        Hit();
    }

    private void Hit()
    {
        if (type.splashRadius > 0f) HitArea();
        else HitTarget();

        Destroy(gameObject);
    }

    private void HitTarget()
    {
        if (target != null) Affect(target, damage);
    }

    private void HitArea()
    {
        IReadOnlyList<Enemy> enemies = EnemyRegistry.Active;

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            Vector3 position = enemy.transform.position;

            if (!SplashMath.IsWithin(aimPoint.x, aimPoint.y, position.x, position.y, type.splashRadius)) continue;

            Affect(enemy, SplashMath.Damage(damage, enemy == target));
        }
    }

    private void Affect(Enemy enemy, float amount)
    {
        if (amount > 0f) enemy.TakeDamage(amount, type.ignoresArmor);

        if (type.slowFraction > 0f && type.slowDuration > 0f)
            enemy.ApplySlow(type.slowFraction, type.slowDuration);
    }
}
