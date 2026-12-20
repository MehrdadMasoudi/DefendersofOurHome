using UnityEngine;

public class ExpandingRing : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color color;
    private float targetScale;
    private float duration;
    private float age;

    public static void Spawn(Sprite sprite, Vector3 position, Color color, float radius, float duration)
    {
        if (sprite == null) return;

        GameObject go = new GameObject("Ring");
        go.transform.position = position;
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<ExpandingRing>().Play(sprite, color, radius, duration);
    }

    private void Play(Sprite sprite, Color ringColor, float radius, float seconds)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingLayerName = "Towers";
        spriteRenderer.sortingOrder = 40;

        color = ringColor;
        duration = seconds;
        targetScale = radius * 2f / Mathf.Max(0.0001f, sprite.bounds.size.x);

        Apply(0f);
    }

    private void Update()
    {
        age += Time.deltaTime;

        if (age >= duration)
        {
            Destroy(gameObject);
            return;
        }

        Apply(age / duration);
    }

    private void Apply(float t)
    {
        transform.localScale = Vector3.one * (targetScale * Easing.OutCubic(t));
        spriteRenderer.color = new Color(color.r, color.g, color.b, color.a * (1f - t));
    }
}
