using UnityEngine;

public class DebugHud : MonoBehaviour
{
    private static readonly Color GainColor = new Color(0.5f, 1f, 0.5f);
    private static readonly Color SpendColor = new Color(1f, 0.5f, 0.5f);

    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private float countSpeed = 8f;
    [SerializeField] private float tintSeconds = 0.35f;

    private Color tint = Color.white;
    private float shownGold;
    private float tintLeft;
    private int lastGold;

    private void Start()
    {
        lastGold = economyManager.Economy.Gold;
        shownGold = lastGold;
    }

    private void Update()
    {
        int gold = economyManager.Economy.Gold;

        if (gold != lastGold)
        {
            tint = gold > lastGold ? GainColor : SpendColor;
            tintLeft = tintSeconds;
            lastGold = gold;
        }

        tintLeft = Mathf.Max(0f, tintLeft - Time.unscaledDeltaTime);
        shownGold = SmoothValue.Step(shownGold, gold, Time.unscaledDeltaTime, countSpeed);
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.skin.label.richText = true;
        GUI.skin.button.fontSize = 28;

        Economy economy = economyManager.Economy;
        string goldColor = ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.white, tint, tintLeft / tintSeconds));

        GUI.Label(new Rect(10f, 10f, 900f, 40f),
            "Wave: " + waveManager.CurrentWave + "   <color=#" + goldColor + ">Gold: " + Mathf.RoundToInt(shownGold) + "</color>   Lives: " + economy.Lives);

        if (!waveManager.IsInBreak) return;

        GUI.Label(new Rect(10f, 50f, 800f, 40f), "Next wave in " + waveManager.BreakRemaining.ToString("0.0") + "s");

        if (GuiInput.Button(new Rect(10f, 95f, 460f, 50f), "Call next wave (+" + waveManager.EarlyCallBonus + " gold)"))
            waveManager.RequestEarlyCall();
    }
}
