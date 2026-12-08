using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerType type;

    private readonly List<TargetCandidate> candidates = new List<TargetCandidate>();
    private float cooldown;

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        Enemy target = FindTarget();
        if (target == null) return;

        Shoot(target);
        cooldown = 1f / type.fireRate;
    }

    private Enemy FindTarget()
    {
        IReadOnlyList<Enemy> enemies = EnemyRegistry.Active;
        FillCandidates(enemies);

        Vector3 position = transform.position;
        int index = TargetSelector.SelectFirst(position.x, position.y, type.range, type.targetsAir, candidates);
        return index < 0 ? null : enemies[index];
    }

    private void FillCandidates(IReadOnlyList<Enemy> enemies)
    {
        candidates.Clear();

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            Vector3 position = enemy.transform.position;
            candidates.Add(new TargetCandidate(position.x, position.y, enemy.Progress, enemy.IsFlying));
        }
    }

    private void Shoot(Enemy target)
    {
        Projectile projectile = Instantiate(type.projectilePrefab, transform.position, Quaternion.identity);
        projectile.Launch(target, type.damage, type.projectileSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        if (type == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, type.range);
    }
}
