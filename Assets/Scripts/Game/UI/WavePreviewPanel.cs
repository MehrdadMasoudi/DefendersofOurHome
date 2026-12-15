using System.Collections.Generic;
using UnityEngine;

public class WavePreviewPanel : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;

    private List<KeyValuePair<EnemyKind, int>> summary = new List<KeyValuePair<EnemyKind, int>>();
    private int shownWave = -1;
    private int shownCount = -1;

    private void Update()
    {
        int count = waveManager.Upcoming.Count;
        if (waveManager.UpcomingWave == shownWave && count == shownCount) return;

        shownWave = waveManager.UpcomingWave;
        shownCount = count;
        summary = EnemyCounts.Summarize(waveManager.Upcoming);
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 22;

        Rect panel = new Rect(10f, 160f, 300f, 48f + summary.Count * 32f);
        GUILayout.BeginArea(panel, GUI.skin.box);

        GUILayout.Label("Next: wave " + shownWave);

        foreach (KeyValuePair<EnemyKind, int> entry in summary)
            GUILayout.Label(entry.Key + " x" + entry.Value);

        GUILayout.EndArea();
    }
}
