using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChoiceOption
{
    public string label;
    public string description;
    public ChoiceEffect[] effects;

    public int RequiredGold()
    {
        int total = 0;
        if (effects == null) return total;

        foreach (ChoiceEffect effect in effects)
        {
            if (effect.kind == ChoiceEffectKind.LoseGold) total += Mathf.RoundToInt(effect.amount);
        }

        return total;
    }

    public string Summary()
    {
        if (!string.IsNullOrEmpty(description)) return description;
        if (effects == null || effects.Length == 0) return "Nothing happens.";

        List<string> lines = new List<string>();

        foreach (ChoiceEffect effect in effects)
            lines.Add(effect.Describe());

        return string.Join("\n", lines);
    }
}

[CreateAssetMenu(menuName = "Tower Defense/Choice Event")]
public class ChoiceEvent : ScriptableObject
{
    public string title = "A choice";
    [TextArea] public string description;
    public float weight = 1f;
    public int minWave = 1;
    public int minTowers;
    public int minEmptySpots;
    public int minGold;
    public ChoiceOption[] options;
}
