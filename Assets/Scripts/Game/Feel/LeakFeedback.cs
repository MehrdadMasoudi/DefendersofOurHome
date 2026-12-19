using UnityEngine;

public class LeakFeedback : MonoBehaviour
{
    [SerializeField] private float flashSeconds = 0.35f;
    [SerializeField] private float maxAlpha = 0.35f;
    [SerializeField] private float shakeMagnitude = 0.15f;
    [SerializeField] private float shakeDuration = 0.25f;

    private float hideAt;

    private void OnEnable()
    {
        FeelEvents.EnemyLeaked += OnLeaked;
    }

    private void OnDisable()
    {
        FeelEvents.EnemyLeaked -= OnLeaked;
    }

    private void OnLeaked(Vector3 position, int lives)
    {
        hideAt = Time.unscaledTime + flashSeconds;

        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(shakeMagnitude * Mathf.Min(lives, 3), shakeDuration);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;

        float left = hideAt - Time.unscaledTime;
        if (left <= 0f) return;

        GUI.color = new Color(1f, 0.1f, 0.1f, maxAlpha * left / flashSeconds);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
