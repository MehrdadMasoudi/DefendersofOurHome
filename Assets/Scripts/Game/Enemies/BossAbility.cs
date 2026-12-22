using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class BossAbility : MonoBehaviour
{
    [SerializeField] private float healInterval = 6f;
    [SerializeField] private float healRadius = 2.5f;
    [SerializeField] private float healFraction = 0.08f;
    [SerializeField, Range(0f, 1f)] private float enrageBelow = 0.5f;
    [SerializeField] private float enrageSpeed = 1.4f;
    [SerializeField] private string enrageMessage = "The boss is enraged!";

    private Enemy self;
    private float timer;
    private bool enraged;

    private void Awake()
    {
        self = GetComponent<Enemy>();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= healInterval)
        {
            timer = 0f;
            HealNearby();
        }

        if (!enraged && self.HealthFraction <= enrageBelow) Enrage();
    }

    private void HealNearby()
    {
        var enemies = EnemyRegistry.Active;

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy other = enemies[i];
            if (other == self) continue;

            if (Vector2.Distance(other.transform.position, transform.position) <= healRadius)
                other.Heal(other.MaxHp * healFraction);
        }
    }

    private void Enrage()
    {
        enraged = true;
        self.SetSpeedScale(enrageSpeed);
        Announcements.Show(enrageMessage);

        if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.2f, 0.4f);
    }
}
