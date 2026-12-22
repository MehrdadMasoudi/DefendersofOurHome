using System;
using UnityEngine;

public static class FeelEvents
{
    public static event Action<Tower> TowerBuilt;
    public static event Action<Tower> TowerUpgraded;
    public static event Action<Tower> TowerFired;
    public static event Action<Vector3> TowerSold;
    public static event Action<Vector3> TowerDestroyed;
    public static event Action<Vector3> ProjectileImpact;
    public static event Action<Vector3, float> Explosion;
    public static event Action<Vector3, int> GoldGained;
    public static event Action<Vector3, int> EnemyLeaked;

    public static void RaiseTowerBuilt(Tower tower)
    {
        TowerBuilt?.Invoke(tower);
    }

    public static void RaiseTowerUpgraded(Tower tower)
    {
        TowerUpgraded?.Invoke(tower);
    }

    public static void RaiseTowerFired(Tower tower)
    {
        TowerFired?.Invoke(tower);
    }

    public static void RaiseTowerSold(Vector3 position)
    {
        TowerSold?.Invoke(position);
    }

    public static void RaiseTowerDestroyed(Vector3 position)
    {
        TowerDestroyed?.Invoke(position);
    }

    public static void RaiseProjectileImpact(Vector3 position)
    {
        ProjectileImpact?.Invoke(position);
    }

    public static void RaiseExplosion(Vector3 position, float radius)
    {
        Explosion?.Invoke(position, radius);
    }

    public static void RaiseGoldGained(Vector3 position, int amount)
    {
        GoldGained?.Invoke(position, amount);
    }

    public static void RaiseEnemyLeaked(Vector3 position, int lives)
    {
        EnemyLeaked?.Invoke(position, lives);
    }
}
