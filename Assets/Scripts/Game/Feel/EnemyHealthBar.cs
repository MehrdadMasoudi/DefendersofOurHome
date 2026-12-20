using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Enemy enemy;
    [SerializeField] private Sprite barSprite;

    [Header("Appearance")]
    [SerializeField] private Vector2 size = new Vector2(0.6f, 0.08f);
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.55f, 0f);

    [SerializeField]
    private Color backColor =
        new Color(0.1f, 0.1f, 0.15f, 0.9f);

    [SerializeField]
    private Color fullColor =
        new Color(0.45f, 0.85f, 0.4f);

    [SerializeField]
    private Color lowColor =
        new Color(0.9f, 0.3f, 0.25f);

    [Header("Visibility")]
    [SerializeField] private bool showWhenFullHealth = false;

    private GameObject root;
    private Transform fill;
    private SpriteRenderer fillRenderer;

    private void Awake()
    {
        if (enemy == null)
            enemy = GetComponent<Enemy>();

        if (enemy == null)
        {
            Debug.LogError("EnemyHealthBar: Enemy component missing!", this);
            enabled = false;
            return;
        }

        if (barSprite == null)
        {
            Debug.LogError("EnemyHealthBar: Bar Sprite is not assigned!", this);
            enabled = false;
            return;
        }

        // Find the enemy's visual renderer.
        SpriteRenderer sourceRenderer =
            GetComponentInChildren<SpriteRenderer>();

        int sortingLayer = sourceRenderer != null
            ? sourceRenderer.sortingLayerID
            : SortingLayer.NameToID("Towers");

        int sortingOrder = sourceRenderer != null
            ? sourceRenderer.sortingOrder + 10
            : 60;

        // Create the health bar.
        root = new GameObject("HealthBar");
        root.transform.SetParent(transform, false);
        root.transform.localPosition = offset;

        CreateBar("Back", backColor, sortingLayer, sortingOrder);

        fillRenderer = CreateBar(
            "Fill",
            fullColor,
            sortingLayer,
            sortingOrder + 1
        );

        fill = fillRenderer.transform;

        root.SetActive(true);
    }

    private void LateUpdate()
    {
        if (enemy == null || root == null)
            return;

        float fraction = Mathf.Clamp01(enemy.HealthFraction);

        // Show the bar even when the enemy has full health.
        bool shouldShow = showWhenFullHealth || fraction < 0.999f;

        root.SetActive(shouldShow);

        if (!shouldShow)
            return;

        // Resize the fill according to remaining health.
        fill.localScale = new Vector3(
            size.x * fraction,
            size.y,
            1f
        );

        // Keep the fill aligned to the left.
        fill.localPosition = new Vector3(
            -size.x * 0.5f + size.x * fraction * 0.5f,
            0f,
            0f
        );

        // Change from green to red as health decreases.
        fillRenderer.color = Color.Lerp(
            lowColor,
            fullColor,
            fraction
        );
    }

    private SpriteRenderer CreateBar(
        string name,
        Color color,
        int sortingLayer,
        int sortingOrder)
    {
        GameObject bar = new GameObject(name);

        bar.transform.SetParent(root.transform, false);

        bar.transform.localScale = new Vector3(
            size.x,
            size.y,
            1f
        );

        SpriteRenderer spriteRenderer =
            bar.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = barSprite;
        spriteRenderer.color = color;

        // Make sure the health bar renders above the enemy.
        spriteRenderer.sortingLayerID = sortingLayer;
        spriteRenderer.sortingOrder = sortingOrder;

        return spriteRenderer;
    }
}