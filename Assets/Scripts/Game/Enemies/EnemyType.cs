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
}
