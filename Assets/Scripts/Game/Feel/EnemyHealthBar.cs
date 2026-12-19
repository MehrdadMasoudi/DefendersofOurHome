using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private Sprite barSprite;
    [SerializeField] private Vector2 size = new Vector2(0.6f, 0.08f);
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.55f, 0f);
    [SerializeField] private Color backColor = new Color(0.1f, 0.1f, 0.15f, 0.8f);
    [SerializeField] private Color fullColor = new Color(0.45f, 0.85f, 0.4f);
    [SerializeField] private Color lowColor = new Color(0.9f, 0.3f, 0.25f);

    private GameObject root;
    private Transform fill;
    private SpriteRenderer fillRenderer;

    private void Awake()
    {
        if (enemy == null) enemy = GetComponent<Enemy>();

        root = new GameObject("HealthBar");
        root.transform.SetParent(transform, false);
        root.transform.localPosition = offset;

        CreateBar("Back", backColor, 60);
        fillRenderer = CreateBar("Fill", fullColor, 61);
        fill = fillRenderer.transform;

        root.SetActive(false);
    }

    private void LateUpdate()
    {
        float fraction = enemy.HealthFraction;

        root.SetActive(fraction < 0.999f);
        if (!root.activeSelf) return;

        fill.localScale = new Vector3(size.x * fraction, size.y, 1f);
        fill.localPosition = new Vector3(-size.x * 0.5f + size.x * fraction * 0.5f, 0f, 0f);
        fillRenderer.color = Color.Lerp(lowColor, fullColor, fraction);
    }

    private SpriteRenderer CreateBar(string name, Color color, int order)
    {
        GameObject bar = new GameObject(name);
        bar.transform.SetParent(root.transform, false);
        bar.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer spriteRenderer = bar.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = barSprite;
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = order;
        return spriteRenderer;
    }
}
