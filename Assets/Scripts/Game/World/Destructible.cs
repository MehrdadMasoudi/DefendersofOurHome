using UnityEngine;

public class Destructible : MonoBehaviour
{
    private const float ShakeMagnitude = 0.2f;
    private const float ShakeDuration = 0.4f;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite crackedSprite;
    [SerializeField] private Sprite ruinedSprite;
    [SerializeField] private GameObject[] hideWhenRuined;
    [SerializeField] private GameObject[] revealWhenRuined;

    public void Crack()
    {
        Show(crackedSprite);
    }

    public void Collapse()
    {
        Show(ruinedSprite);

        foreach (GameObject target in hideWhenRuined) target.SetActive(false);
        foreach (GameObject target in revealWhenRuined) target.SetActive(true);

        if (CameraShake.Instance != null) CameraShake.Instance.Shake(ShakeMagnitude, ShakeDuration);
    }

    private void Show(Sprite sprite)
    {
        if (spriteRenderer != null && sprite != null) spriteRenderer.sprite = sprite;
    }
}
