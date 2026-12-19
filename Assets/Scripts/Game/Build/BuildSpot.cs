using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [SerializeField] private string description = "Standard spot";
    [SerializeField] private float rangeMultiplier = 1f;
    [SerializeField] private SpriteRenderer marker;

    [Header("Feel")]
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseAmount = 0.1f;
    [SerializeField] private float hoverScale = 1.3f;

    private Vector3 markerBaseScale = Vector3.one;
    private float phase;
    private float hoverBlend;
    private bool hovered;

    public Tower Tower { get; private set; }
    public string Description => description;
    public float RangeMultiplier => rangeMultiplier;
    public Vector3 Position => transform.position;

    private void Awake()
    {
        phase = Random.value * Mathf.PI * 2f;

        if (marker != null) markerBaseScale = marker.transform.localScale;
    }

    private void Update()
    {
        if (marker == null || !marker.enabled) return;

        hoverBlend = Mathf.MoveTowards(hoverBlend, hovered ? 1f : 0f, Time.unscaledDeltaTime * 8f);

        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed + phase) * pulseAmount;
        marker.transform.localScale = markerBaseScale * Mathf.Lerp(pulse, hoverScale, hoverBlend);
    }

    public void SetHovered(bool value)
    {
        hovered = value;
    }

    public void Occupy(Tower tower)
    {
        Tower = tower;
        hovered = false;
        SetMarker(false);
    }

    public void Free()
    {
        Tower = null;
        SetMarker(true);
    }

    private void SetMarker(bool visible)
    {
        if (marker != null) marker.enabled = visible;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Tower == null ? Color.green : Color.gray;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }
}
