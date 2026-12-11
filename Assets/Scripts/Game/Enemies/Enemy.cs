using UnityEngine;

[RequireComponent(typeof(PathFollower))]
public class Enemy : MonoBehaviour
{
    private readonly SlowEffect slow = new SlowEffect();
    private PathFollower follower;
    private Health health;
    private Economy economy;
    private EnemyType type;
    private int reward;
    private bool finished;

    public bool IsFlying => type.isFlying;
    public float Progress => follower.Traveled;
    public float CurrentHp => health.Current;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
    }

    private void Update()
    {
        if (health == null) return;

        slow.Tick(Time.deltaTime);
        follower.SpeedMultiplier = slow.Multiplier;
    }

    public void Initialize(EnemyType enemyType, int wave, Waypoints path, Economy gameEconomy)
    {
        type = enemyType;
        economy = gameEconomy;
        reward = WaveScaling.EnemyReward(type.reward, wave);
        health = new Health(WaveScaling.EnemyHp(type.baseHp, wave));

        follower.SetSpeed(type.speed);
        follower.ReachedGoal += OnReachedGoal;
        follower.Begin(path);

        EnemyRegistry.Add(this);
    }

    public void TakeDamage(float damage)
    {
        if (finished) return;
        if (health.TakeDamage(damage, type.armor)) Kill();
    }

    public void ApplySlow(float fraction, float duration)
    {
        if (finished) return;
        slow.Apply(fraction, duration);
    }

    private void Kill()
    {
        finished = true;
        economy.AddGold(reward);
        Remove();
    }

    private void OnReachedGoal()
    {
        if (finished) return;

        finished = true;
        economy.LoseLives(type.leakDamage);
        Remove();
    }

    private void Remove()
    {
        EnemyRegistry.Remove(this);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        EnemyRegistry.Remove(this);
    }
}
