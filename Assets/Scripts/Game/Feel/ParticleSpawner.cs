using UnityEngine;

public static class ParticleSpawner
{
    public static void Burst(Sprite sprite, Vector3 position, int count, Color color, float speed, float lifetime, float size)
    {
        if (sprite == null) return;

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Particle");
            go.transform.position = position;
            go.transform.localScale = Vector3.one * size;

            SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingLayerName = "Towers";
            spriteRenderer.sortingOrder = 50;

            Vector2 velocity = Random.insideUnitCircle.normalized * speed * Random.Range(0.5f, 1f);
            go.AddComponent<BurstParticle>().Launch(velocity, lifetime);
        }
    }
}
