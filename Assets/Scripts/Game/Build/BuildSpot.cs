using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [SerializeField] private string description = "Standard spot";
    [SerializeField] private float rangeMultiplier = 1f;
    [SerializeField] private SpriteRenderer marker;

    public Tower Tower { get; private set; }
    public string Description => description;
    public float RangeMultiplier => rangeMultiplier;
    public Vector3 Position => transform.position;

    public void Occupy(Tower tower)
    {
        Tower = tower;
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
