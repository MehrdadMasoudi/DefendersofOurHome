using System.Collections.Generic;
using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [SerializeField] private string id;
    [SerializeField] private string description = "Standard spot";
    [SerializeField] private float rangeMultiplier = 1f;
    [SerializeField] private int clearCost = 30;
    [SerializeField] private SpriteRenderer marker;
    [SerializeField] private GameObject ruinVisual;
    [SerializeField] private SpriteRenderer ruinRenderer;
    [SerializeField] private Sprite[] ruinSprites = new Sprite[5];
    [SerializeField] private bool hideAllChildSprites = true;

    [Header("Feel")]
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseAmount = 0.1f;
    [SerializeField] private float hoverScale = 1.3f;

    private SpriteRenderer[] visuals;
    private Vector3 markerBaseScale = Vector3.one;
    private float phase;
    private float hoverBlend;
    private bool visualsShown = true;
    private bool hovered;

    public Tower Tower { get; private set; }
    public bool IsRuined { get; private set; }
    public string Id => id;
    public string Description => description;
    public float RangeMultiplier => rangeMultiplier;
    public int ClearCost => clearCost;
    public Vector3 Position => transform.position;

    private void Awake()
    {
        phase = Random.value * Mathf.PI * 2f;
        visuals = FindVisuals();

        if (marker != null) markerBaseScale = marker.transform.localScale;

        if (ruinVisual != null)
        {
            ruinVisual.SetActive(false);
            if (ruinRenderer == null) ruinRenderer = ruinVisual.GetComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (marker == null || !visualsShown) return;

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
        ShowVisuals(false);
    }

    public void Free()
    {
        Tower = null;
        ShowVisuals(true);
    }

    public void Ruin()
    {
        Tower = null;
        IsRuined = true;
        hovered = false;
        ShowVisuals(false);

        if (ruinVisual != null) ruinVisual.SetActive(true);

        if (ruinRenderer != null && ruinSprites != null && ruinSprites.Length > 0)
            ruinRenderer.sprite = ruinSprites[Random.Range(0, ruinSprites.Length)];
    }

    public void ClearRuins()
    {
        IsRuined = false;

        if (ruinVisual != null) ruinVisual.SetActive(false);
        ShowVisuals(true);
    }

    private SpriteRenderer[] FindVisuals()
    {
        Transform root = hideAllChildSprites || marker == null ? transform : marker.transform;
        List<SpriteRenderer> found = new List<SpriteRenderer>();

        foreach (SpriteRenderer candidate in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            bool inRuin = ruinVisual != null && candidate.transform.IsChildOf(ruinVisual.transform);
            if (!inRuin) found.Add(candidate);
        }

        return found.ToArray();
    }

    private void ShowVisuals(bool visible)
    {
        visualsShown = visible;

        foreach (SpriteRenderer visual in visuals)
        {
            if (visual != null) visual.enabled = visible;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Tower == null ? Color.green : Color.gray;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }
}