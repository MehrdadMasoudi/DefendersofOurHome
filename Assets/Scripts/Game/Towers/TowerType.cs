using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Tower Type")]
public class TowerType : ScriptableObject
{
    public string displayName = "Arrow";
    public Tower prefab;
    public Projectile projectilePrefab;
    public int cost = 50;
    public float damage = 10f;
    public float range = 3f;
    public float fireRate = 2f;
    public float projectileSpeed = 12f;
    public bool targetsAir = true;
}
