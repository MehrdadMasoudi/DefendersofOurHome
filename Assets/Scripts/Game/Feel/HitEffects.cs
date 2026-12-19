using UnityEngine;

public class HitEffects : MonoBehaviour
{
    [SerializeField] private Sprite particleSprite;
    [SerializeField] private Color color = new Color(1f, 0.8f, 0.3f);
    [SerializeField] private int particlesPerBurst = 8;
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float lifetime = 0.4f;
    [SerializeField] private float size = 0.12f;

    private void OnEnable()
    {
        Enemy.Died += Burst;
    }

    private void OnDisable()
    {
        Enemy.Died -= Burst;
    }

    private void Burst(Vector3 position)
    {
        ParticleSpawner.Burst(particleSprite, position, particlesPerBurst, color, speed, lifetime, size);
    }
}
