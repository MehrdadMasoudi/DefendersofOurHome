using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Tower Type")]
public class TowerType : ScriptableObject
{
    public string displayName = "Arrow";
    [TextArea] public string description;
    public Sprite icon;
    public Tower prefab;
    public Projectile projectilePrefab;
    public DamageType damageType = DamageType.Pierce;
    public int cost = 50;
    public float damage = 10f;
    public float range = 3f;
    public float fireRate = 2f;
    public float projectileSpeed = 12f;
    public bool targetsAir = true;
    public bool ignoresArmor;
    public TargetingMode defaultTargeting = TargetingMode.First;

    [Header("Splash")]
    public float splashRadius = 0f;

    [Header("Slow")]
    public float slowFraction = 0f;
    public float slowDuration = 1.5f;

    [Header("Specializations")]
    public int branchLevel = 3;
    public TowerBranch[] branches;
}
