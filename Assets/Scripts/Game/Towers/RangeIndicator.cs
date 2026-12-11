using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RangeIndicator : MonoBehaviour
{
    [Range(0.5f, 1f)]
    [SerializeField] private float circleFill = 1f;

    private SpriteRenderer spriteRenderer;

    public void SetRadius(float radius)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer.sprite == null) return;

        float spriteDiameter = spriteRenderer.sprite.bounds.size.x * circleFill;
        float parentScale = transform.parent == null ? 1f : Mathf.Max(0.0001f, transform.parent.lossyScale.x);
        transform.localScale = Vector3.one * (radius * 2f / spriteDiameter / parentScale);
    }
}
