using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Tower Branch")]
public class TowerBranch : ScriptableObject
{
    public string displayName = "Rapid Fire";
    [TextArea] public string description;
    public Sprite icon;
    public Sprite towerSprite;
    public Color towerTint = Color.white;
    public int cost = 100;
    public float damageMultiplier = 1f;
    public float extraDamage = 0f;
    public float rangeMultiplier = 1f;
    public float fireRateMultiplier = 1f;
    public float extraSplashRadius = 0f;
    public float extraSlow = 0f;
    public bool ignoresArmor;
}
