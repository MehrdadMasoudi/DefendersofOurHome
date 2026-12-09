using UnityEngine;

public class DebugHud : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.skin.button.fontSize = 28;

        Economy economy = economyManager.Economy;
        GUI.Label(new Rect(10f, 10f, 800f, 40f), $"Wave: {waveManager.CurrentWave}   Gold: {economy.Gold}   Lives: {economy.Lives}");

        if (!waveManager.IsInBreak) return;

        GUI.Label(new Rect(10f, 50f, 800f, 40f), $"Next wave in {waveManager.BreakRemaining:0.0}s");

        if (GUI.Button(new Rect(10f, 95f, 460f, 50f), $"Call next wave (+{waveManager.EarlyCallBonus} gold)"))
            waveManager.RequestEarlyCall();
    }
}
