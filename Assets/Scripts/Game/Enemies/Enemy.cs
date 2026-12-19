using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private readonly SlowEffect slow = new SlowEffect();
    private IEnemyMover mover;
    private Health health;
    private Economy economy;
    private EnemyType type;
    private int reward;
    private bool finished;

    public static event Action<Vector3, float> Damaged;
    public static event Action<Vector3> Died;

    public event Action DamageTaken;

    public EnemyKind Kind => type.kind;
    public bool IsFlying => type.isFlying;
    public float Progress => mover.Progress;
    public float CurrentHp => health.Current;
    public float HealthFraction => health == null ? 1f : health.Current / health.Max;

    private void Awake()
    {
        mover = GetComponent<IEnemyMover>();
    }

    private void Update()
    {
        if (health == null) return;

        slow.Tick(Time.deltaTime);
        mover.SpeedMultiplier = slow.Multiplier;
    }

    public void Initialize(EnemyType enemyType, int wave, Waypoints path, Economy gameEconomy)
    {
        type = enemyType;
        economy = gameEconomy;
        reward = WaveScaling.EnemyReward(type.reward, wave);
        health = new Health(WaveScaling.EnemyHp(type.baseHp, wave));

        mover.SetSpeed(type.speed);
        mover.ReachedGoal += OnReachedGoal;
        mover.Begin(path);

        EnemyRegistry.Add(this);
    }

    public void TakeDamage(float damage, bool ignoreArmor = false)
    {
        if (finished) return;

        float before = health.Current;
        bool dead = health.TakeDamage(damage, ignoreArmor ? 0f : type.armor);
        float dealt = before - health.Current;

        Damaged?.Invoke(transform.position, dealt);
        if (dealt > 0f) DamageTaken?.Invoke();

        if (dead) Kill();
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
        FeelEvents.RaiseGoldGained(transform.position, reward);
        Died?.Invoke(transform.position);
        Remove();
    }

    private void OnReachedGoal()
    {
        if (finished) return;

        finished = true;
        economy.LoseLives(type.leakDamage);
        FeelEvents.RaiseEnemyLeaked(transform.position, type.leakDamage);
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
