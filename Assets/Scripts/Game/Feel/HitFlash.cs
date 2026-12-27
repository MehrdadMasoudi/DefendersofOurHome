using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] private float duration = 0.08f;

    private Color baseColor;
    private float remaining;

    public void Tint(Color tint)
    {
        if (spriteRenderer == null) return;

        baseColor *= tint;
        spriteRenderer.color = baseColor;
    }

    private void Awake()
    {
        if (enemy == null) enemy = GetComponentInParent<Enemy>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        baseColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        enemy.DamageTaken += Flash;
    }

    private void OnDisable()
    {
        enemy.DamageTaken -= Flash;
    }

    private void Flash()
    {
        remaining = duration;
        spriteRenderer.color = flashColor;
    }

    private void Update()
    {
        if (remaining <= 0f) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f) spriteRenderer.color = baseColor;
    }
}
