using UnityEngine;

public class BurstParticle : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector2 velocity;
    private float lifetime;
    private float age;

    public void Launch(Vector2 startVelocity, float life)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        velocity = startVelocity;
        lifetime = life;
    }

    private void Update()
    {
        age += Time.deltaTime;

        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(velocity * Time.deltaTime);

        Color color = spriteRenderer.color;
        color.a = 1f - age / lifetime;
        spriteRenderer.color = color;
    }
}
