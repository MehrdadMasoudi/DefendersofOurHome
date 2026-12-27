
using UnityEngine;

public class RouteCallMarker : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private string routeId;
    [SerializeField] private GameObject icon;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float clickRadius = 0.6f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.12f;

    private Vector3 baseScale = Vector3.one;
    private Vector3 iconWorldPos;
    private SpriteRenderer iconRenderer;
    private bool wasVisible;

    private void Start()
    {
        if (worldCamera == null)
            worldCamera = Camera.main;

        if (icon != null)
        {
            iconRenderer = icon.GetComponentInChildren<SpriteRenderer>(true);

            baseScale = icon.transform.localScale;
            icon.SetActive(false);

            if (iconRenderer != null)
                iconRenderer.enabled = false;
        }

        Waypoints path = GetComponentInChildren<Waypoints>();

        if (path != null && path.Count > 0)
            iconWorldPos = path.Get(0);
        else
            iconWorldPos = transform.position;

        if (icon != null)
            icon.transform.position = iconWorldPos;
    }

    private void Update()
    {
        if (waveManager == null || icon == null)
            return;

        bool visible = waveManager.IsInBreak &&
                       waveManager.UpcomingUsesRoute(routeId);

        if (visible != wasVisible)
        {
            icon.SetActive(visible);

            if (iconRenderer != null)
                iconRenderer.enabled = visible;

            if (visible)
                icon.transform.localScale = baseScale;
        }

        if (visible)
        {
            icon.transform.position = iconWorldPos;

            float pulse = 1f +
                Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;

            icon.transform.localScale = baseScale * pulse;
        }

        wasVisible = visible;

        if (!visible || Time.timeScale <= 0f)
            return;

        if (PointerInput.Pressed && IsPointerOver() && !PointerInput.IsOverUI(PointerInput.ScreenPosition))
            waveManager.RequestEarlyCall();
    }

    private bool IsPointerOver()
    {
        if (worldCamera == null)
            return false;

        Vector2 screen = PointerInput.ScreenPosition;

        float depth = -worldCamera.transform.position.z;

        Vector3 world = worldCamera.ScreenToWorldPoint(
            new Vector3(screen.x, screen.y, depth)
        );

        return Vector2.Distance(world, iconWorldPos) <= clickRadius;
    }
}
