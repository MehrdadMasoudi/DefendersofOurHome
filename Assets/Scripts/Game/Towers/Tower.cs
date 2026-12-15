using System;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerType type;
    [SerializeField] private RangeIndicator rangeIndicator;

    private readonly List<TargetCandidate> candidates = new List<TargetCandidate>();
    private float cooldown;

    public TowerType Type => type;
    public TargetingMode Mode { get; private set; }
    public int Level { get; private set; } = 1;
    public int TotalInvested { get; private set; }
    public float RangeMultiplier { get; private set; } = 1f;

    public float Damage => TowerStats.Damage(type.damage, Level);
    public float Range => TowerStats.Range(type.range, Level) * RangeMultiplier;
    public float FireRate => TowerStats.FireRate(type.fireRate, Level);
    public int UpgradeCost => TowerStats.UpgradeCost(type.cost, Level);
    public int SellValue => TowerStats.SellRefund(TotalInvested);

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
        projectile.Launch(target, Damage, type);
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
