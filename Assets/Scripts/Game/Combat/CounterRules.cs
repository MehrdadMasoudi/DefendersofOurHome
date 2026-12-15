using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Counter Rules")]
public class CounterRules : ScriptableObject
{
    [System.Serializable]
    public struct Rule
    {
        public DamageType damageType;
        public EnemyKind enemy;
        public float multiplier;
    }

    [SerializeField] private Rule[] rules;

    public CounterTable Build()
    {
        CounterTable table = new CounterTable();

        foreach (Rule rule in rules)
            table.Set(rule.damageType, rule.enemy, rule.multiplier);

        return table;
    }
}
