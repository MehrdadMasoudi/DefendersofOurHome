using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceOptionButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text summary;

    public Button Button => button;

    public void Show(int number, ChoiceOption option)
    {
        title.text = number + ".  " + option.label;
        summary.text = option.Summary();
    }

    public void SetAffordable(bool value)
    {
        button.interactable = value;
        group.alpha = value ? 1f : 0.45f;
    }
}