using UnityEngine;

public class DirectionalSprite : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite sideSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;
    [SerializeField] private bool sideFacesRight = true;
    [SerializeField] private float verticalBias = 1.1f;

    private Vector3 lastPosition;
    private bool facingRight = true;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        lastPosition = transform.position;
        Apply(sideSprite, FlipForSide());
    }

    public void Override(Sprite side, Sprite up, Sprite down)
    {
        if (side != null)
        {
            sideSprite = side;
            upSprite = up;
            downSprite = down;
        }

        Apply(sideSprite, FlipForSide());
    }

    private void LateUpdate()
    {
        Vector3 movement = transform.position - lastPosition;
        lastPosition = transform.position;

        if (movement.sqrMagnitude < 0.0000001f) return;

        if (Mathf.Abs(movement.y) > Mathf.Abs(movement.x) * verticalBias)
            ShowVertical(movement.y > 0f);
        else
            ShowSide(movement.x >= 0f);
    }

    private void ShowSide(bool movingRight)
    {
        facingRight = movingRight;
        Apply(sideSprite, FlipForSide());
    }

    private void ShowVertical(bool movingUp)
    {
        if (movingUp && upSprite != null)
        {
            Apply(upSprite, false);
            return;
        }

        if (!movingUp && downSprite != null)
        {
            Apply(downSprite, false);
            return;
        }

        Apply(sideSprite, FlipForSide());
    }

    private bool FlipForSide()
    {
        return sideFacesRight ? !facingRight : facingRight;
    }

    private void Apply(Sprite sprite, bool flip)
    {
        if (sprite != null) spriteRenderer.sprite = sprite;
        spriteRenderer.flipX = flip;
    }
}
