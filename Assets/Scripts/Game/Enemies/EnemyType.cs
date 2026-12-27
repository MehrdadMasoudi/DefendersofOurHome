using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Enemy Type")]
public class EnemyType : ScriptableObject
{
    public string displayName = "Grunt";
    public EnemyKind kind;
    public Enemy prefab;
    public float baseHp = 100f;
    public float speed = 1f;
    public int reward = 8;
    public float armor = 0f;
    public int leakDamage = 1;
    public bool isFlying;

    [Header("Look")]
    public Sprite sideSprite;
    public Sprite upSprite;
    public Sprite downSprite;
    public Color tint = Color.white;
    public float sizeMultiplier = 1f;

    [Header("Variant")]
    public EnemyType variant;
    public int variantFromWave;
    [Range(0f, 1f)] public float variantChance;
}
