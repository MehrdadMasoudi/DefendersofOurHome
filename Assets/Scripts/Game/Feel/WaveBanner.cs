using UnityEngine;

public class WaveBanner : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private float showSeconds = 2.5f;

    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private string subtitle = string.Empty;
    private float hideAt;
    private int wave;

    private void OnEnable()
    {
        if (waveManager != null) waveManager.WaveStarted += Show;
    }

    private void OnDisable()
    {
        if (waveManager != null) waveManager.WaveStarted -= Show;
    }

    private void Show(int newWave)
    {
        wave = newWave;
        subtitle = waveManager.CurrentTitle;
        hideAt = Time.unscaledTime + showSeconds;
    }

    private void OnGUI()
    {
        float left = hideAt - Time.unscaledTime;
        if (left <= 0f) return;

        CreateStyles();

        GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left / 0.5f));
        GUI.Label(new Rect(0f, Screen.height * 0.16f, Screen.width, 90f), "Wave " + wave + " incoming!", titleStyle);

        if (subtitle.Length > 0)
            GUI.Label(new Rect(0f, Screen.height * 0.16f + 80f, Screen.width, 50f), subtitle, subtitleStyle);

        GUI.color = Color.white;
    }

    private void CreateStyles()
    {
        if (titleStyle != null) return;

        titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 64, fontStyle = FontStyle.Bold };
        subtitleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 34 };
    }
}
