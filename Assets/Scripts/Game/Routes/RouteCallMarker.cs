using UnityEngine;

public class RouteCallMarker : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private string routeId;
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float clickRadius = 0.6f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.12f;

    private Vector3 baseScale = Vector3.one;

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;
        if (icon != null) baseScale = icon.transform.localScale;
    }

    private void Update()
    {
        bool visible = waveManager.IsInBreak && waveManager.UpcomingUsesRoute(routeId);

        if (icon != null)
        {
            icon.enabled = visible;
            icon.transform.localScale = baseScale * (1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount);
        }

        if (!visible || Time.timeScale <= 0f) return;

        if (PointerInput.LeftClicked && IsMouseOver()) waveManager.RequestEarlyCall();
    }

    private bool IsMouseOver()
    {
        Vector2 screen = PointerInput.ScreenPosition;
        float depth = -worldCamera.transform.position.z;
        Vector3 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));

        return Vector2.Distance(world, transform.position) <= clickRadius;
    }
}
