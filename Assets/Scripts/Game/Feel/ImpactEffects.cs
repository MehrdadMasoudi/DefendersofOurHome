using UnityEngine;

public class ImpactEffects : MonoBehaviour
{
    [SerializeField] private Sprite particleSprite;
    [SerializeField] private Sprite ringSprite;
    [SerializeField] private Color sparkColor = new Color(1f, 0.9f, 0.5f);
    [SerializeField] private Color explosionColor = new Color(1f, 0.6f, 0.2f, 0.8f);
    [SerializeField] private int sparkCount = 4;
    [SerializeField] private int explosionSparkCount = 12;
    [SerializeField] private float ringSeconds = 0.3f;

    private void OnEnable()
    {
        FeelEvents.ProjectileImpact += OnImpact;
        FeelEvents.Explosion += OnExplosion;
    }

    private void OnDisable()
    {
        FeelEvents.ProjectileImpact -= OnImpact;
        FeelEvents.Explosion -= OnExplosion;
    }

    private void OnImpact(Vector3 position)
    {
        ParticleSpawner.Burst(particleSprite, position, sparkCount, sparkColor, 1.5f, 0.25f, 0.08f);
    }

    private void OnExplosion(Vector3 position, float radius)
    {
        ExpandingRing.Spawn(ringSprite, position, explosionColor, radius, ringSeconds);
        ParticleSpawner.Burst(particleSprite, position, explosionSparkCount, explosionColor, 3f, 0.45f, 0.12f);
    }
}
