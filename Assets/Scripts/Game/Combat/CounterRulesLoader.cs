using UnityEngine;

public class CounterRulesLoader : MonoBehaviour
{
    [SerializeField] private CounterRules rules;

    private void Awake()
    {
        Counters.Table = rules != null ? rules.Build() : new CounterTable();
    }
}
