using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private readonly SlowEffect slow = new SlowEffect();
    private IEnemyMover mover;
    private Health health;
    private Economy economy;
    private EnemyType type;
    private float speedScale = 1f;
    private int reward;
    private bool finished;
    private Vector3 baseScale;

    public static event Action<Vector3, float> Damaged;
    public static event Action<Vector3> Died;

    public event Action DamageTaken;

    public string DisplayName => type.displayName;
    public EnemyKind Kind => type.kind;
    public bool IsFlying => type.isFlying;
    public float Progress => mover.Progress;
    public float CurrentHp => health == null ? 0f : health.Current;
    public float MaxHp => health == null ? 1f : health.Max;
    public float HealthFraction => health == null ? 1f : health.Current / health.Max;

    private void Awake()
    {
        mover = GetComponent<IEnemyMover>();
        baseScale = transform.localScale;
    }

    private void Update()
    {
        if (health == null) return;

        slow.Tick(Time.deltaTime);
        mover.SpeedMultiplier = slow.Multiplier * speedScale;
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
        ApplyLook();

        EnemyRegistry.Add(this);
    }

    private void ApplyLook()
    {
        transform.localScale = baseScale * type.sizeMultiplier;

        if (TryGetComponent(out HitFlash flash)) flash.Tint(type.tint);

        DirectionalSprite directional = GetComponentInChildren<DirectionalSprite>();
        if (directional != null) directional.Override(type.sideSprite, type.upSprite, type.downSprite);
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

    public void Heal(float amount)
    {
        if (finished) return;
        health.Heal(amount);
    }

    public void SetSpeedScale(float scale)
    {
        speedScale = scale;
    }

    public void ApplySlow(float fraction, float duration)
    {
        if (finished) return;
        slow.Apply(fraction, duration);
    }

    private void Kill()
    {
        finished = true;

        int gold = Modifiers.Current.ScaleGold(reward);
        economy.AddGold(gold);
        FeelEvents.RaiseGoldGained(transform.position, gold);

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