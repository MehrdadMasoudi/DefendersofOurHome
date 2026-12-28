using UnityEngine;
using UnityEngine.UI;

public class LeakFeedback : MonoBehaviour
{
    [SerializeField] private float flashSeconds = 0.35f;
    [SerializeField] private float maxAlpha = 0.35f;
    [SerializeField] private float shakeMagnitude = 0.15f;
    [SerializeField] private float shakeDuration = 0.25f;

    private const int SortingOrder = 120;

    private Image flash;
    private float hideAt;

    private void Awake()
    {
        CanvasGroup view = UiKit.Canvas("LeakCanvas", transform, SortingOrder);
        view.blocksRaycasts = false;
        flash = UiKit.Fill(view.transform, Color.clear);
        flash.raycastTarget = false;
    }

    private void Update()
    {
        float left = Mathf.Max(0f, hideAt - Time.unscaledTime);
        flash.color = new Color(1f, 0.1f, 0.1f, maxAlpha * left / flashSeconds);
    }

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
}
