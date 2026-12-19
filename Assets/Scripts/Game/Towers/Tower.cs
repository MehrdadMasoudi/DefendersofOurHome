using System;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerType type;
    [SerializeField] private RangeIndicator rangeIndicator;

    private readonly List<TargetCandidate> candidates = new List<TargetCandidate>();
    private float cooldown;

    public event Action<Vector3> Fired;
    public event Action Upgraded;

    public TowerType Type => type;
    public TowerBranch Branch { get; private set; }
    public TargetingMode Mode { get; private set; }
    public int Level { get; private set; } = 1;
    public int TotalInvested { get; private set; }
    public float RangeMultiplier { get; private set; } = 1f;

    public bool CanChooseBranch => Branch == null && Level >= type.branchLevel && type.branches != null && type.branches.Length > 0;

    public float Damage => TowerStats.Damage(type.damage, Level) * BranchDamageMultiplier + BranchExtraDamage;
    public float Range => TowerStats.Range(type.range, Level) * RangeMultiplier * BranchRangeMultiplier;
    public float FireRate => TowerStats.FireRate(type.fireRate, Level) * BranchFireRateMultiplier;
    public int UpgradeCost => TowerStats.UpgradeCost(type.cost, Level);
    public int SellValue => TowerStats.SellRefund(TotalInvested);

    private float BranchDamageMultiplier => Branch == null ? 1f : Branch.damageMultiplier;
    private float BranchExtraDamage => Branch == null ? 0f : Branch.extraDamage;
    private float BranchRangeMultiplier => Branch == null ? 1f : Branch.rangeMultiplier;
    private float BranchFireRateMultiplier => Branch == null ? 1f : Branch.fireRateMultiplier;

    private void Awake()
    {
        if (type != null)
        {
            TotalInvested = type.cost;
            Mode = type.defaultTargeting;
        }

        SetSelected(false);
    }

    public void Initialize(TowerType towerType)
    {
        type = towerType;
        Level = 1;
        Branch = null;
        TotalInvested = type.cost;
        Mode = type.defaultTargeting;
        SetSelected(false);
    }

    public void SetRangeMultiplier(float multiplier)
    {
        RangeMultiplier = multiplier;
        UpdateRangeIndicator();
    }

    public void Upgrade()
    {
        TotalInvested += UpgradeCost;
        Level++;
        UpdateRangeIndicator();
        AnnounceUpgrade();
    }

    public void ChooseBranch(TowerBranch branch)
    {
        if (!CanChooseBranch) return;

        Branch = branch;
        TotalInvested += branch.cost;
        UpdateRangeIndicator();
        AnnounceUpgrade();
    }

    public void CycleMode()
    {
        int modeCount = Enum.GetValues(typeof(TargetingMode)).Length;
        Mode = (TargetingMode)(((int)Mode + 1) % modeCount);
    }

    public void SetSelected(bool selected)
    {
        if (rangeIndicator == null) return;

        rangeIndicator.gameObject.SetActive(selected);
        if (selected) UpdateRangeIndicator();
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        Enemy target = FindTarget();
        if (target == null) return;

        Shoot(target);
        cooldown = 1f / FireRate;
    }

    private Enemy FindTarget()
    {
        IReadOnlyList<Enemy> enemies = EnemyRegistry.Active;
        FillCandidates(enemies);

        Vector3 position = transform.position;
        int index = TargetSelector.Select(Mode, position.x, position.y, Range, type.targetsAir, candidates);
        return index < 0 ? null : enemies[index];
    }

    private void FillCandidates(IReadOnlyList<Enemy> enemies)
    {
        candidates.Clear();

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            Vector3 position = enemy.transform.position;
            candidates.Add(new TargetCandidate(position.x, position.y, enemy.Progress, enemy.IsFlying, enemy.CurrentHp));
        }
    }

    private void Shoot(Enemy target)
    {
        Projectile projectile = Instantiate(type.projectilePrefab, transform.position, Quaternion.identity);
        projectile.Launch(target, Damage, CreateProfile());

        Fired?.Invoke(target.transform.position);
        FeelEvents.RaiseTowerFired(this);
    }

    private void AnnounceUpgrade()
    {
        Upgraded?.Invoke();
        FeelEvents.RaiseTowerUpgraded(this);
    }

    private AttackProfile CreateProfile()
    {
        return new AttackProfile
        {
            Speed = type.projectileSpeed,
            SplashRadius = type.splashRadius + (Branch == null ? 0f : Branch.extraSplashRadius),
            SlowFraction = Mathf.Min(SlowEffect.MaxSlow, type.slowFraction + (Branch == null ? 0f : Branch.extraSlow)),
            SlowDuration = type.slowDuration,
            IgnoresArmor = type.ignoresArmor || (Branch != null && Branch.ignoresArmor),
            DamageType = type.damageType
        };
    }

    private void UpdateRangeIndicator()
    {
        if (rangeIndicator != null) rangeIndicator.SetRadius(Range);
    }

    private void OnDrawGizmosSelected()
    {
        if (type == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, Range);
    }
}
