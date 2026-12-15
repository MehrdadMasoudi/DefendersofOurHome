using UnityEngine;

public class EventBanner : MonoBehaviour
{
    [SerializeField] private WaveEventSchedule schedule;
    [SerializeField] private float showSeconds = 4f;
    [SerializeField] private Color color = new Color(1f, 0.6f, 0.2f);

    private GUIStyle style;
    private string message;
    private float hideAt;

    private void OnEnable()
    {
        if (schedule != null) schedule.Announced += Show;
    }

    private void OnDisable()
    {
        if (schedule != null) schedule.Announced -= Show;
    }

    private void Show(string text)
    {
        message = text;
        hideAt = Time.unscaledTime + showSeconds;
    }

    private void OnGUI()
    {
        float left = hideAt - Time.unscaledTime;
        if (left <= 0f) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 40,
                fontStyle = FontStyle.Bold
            };
        }

        style.normal.textColor = new Color(color.r, color.g, color.b, Mathf.Clamp01(left / 0.5f));
        GUI.Label(new Rect(0f, Screen.height * 0.3f, Screen.width, 70f), message, style);
    }
}
