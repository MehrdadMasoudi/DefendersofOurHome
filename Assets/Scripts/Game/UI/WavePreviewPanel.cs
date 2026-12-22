using System.Collections.Generic;
using UnityEngine;

public class WavePreviewPanel : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;

    private IReadOnlyList<KeyValuePair<EnemyKind, int>> shownCounts;
    private int shownWave = -1;
    private string shownTitle = string.Empty;

    private void Update()
    {
        if (ReferenceEquals(shownCounts, waveManager.UpcomingCounts) && shownWave == waveManager.UpcomingWave) return;

        shownCounts = waveManager.UpcomingCounts;
        shownWave = waveManager.UpcomingWave;
        shownTitle = waveManager.UpcomingTitle;
    }

    private void OnGUI()
    {
        if (shownCounts == null) return;

        GUI.skin.label.fontSize = 22;

        bool running = waveManager.IsWaveRunning;
        bool hasTitle = shownTitle.Length > 0;
        float height = 48f + shownCounts.Count * 32f + (running ? 32f : 0f) + (hasTitle ? 32f : 0f);

        GUILayout.BeginArea(new Rect(10f, 160f, 320f, height), GUI.skin.box);

        if (running) GUILayout.Label("Wave " + waveManager.CurrentWave + ": " + waveManager.RemainingEnemies + " left");

        GUILayout.Label("Next: wave " + shownWave);
        if (hasTitle) GUILayout.Label(shownTitle);

        foreach (KeyValuePair<EnemyKind, int> entry in shownCounts)
            GUILayout.Label(entry.Key + " x" + entry.Value);

        GUILayout.EndArea();
    }
}
