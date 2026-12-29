using System;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    private const float CurseFireRateMultiplier = 0.5f;

    [SerializeField] private TowerType type;
    [SerializeField] private RangeIndicator rangeIndicator;
    [SerializeField] private float collapseSeconds = 0.8f;
    [SerializeField] private Color cursedColor = new Color(0.65f, 0.35f, 0.9f);

    private readonly List<TargetCandidate> candidates = new List<TargetCandidate>();
    private float cooldown;
    private float curseRemaining;
    private bool collapsing;
    private SpriteRenderer[] tintedRenderers;
    private Color[] originalColors;

    public event Action<Vector3> Fired;
    public event Action Upgraded;
    public event Action Cursed;
    public event Action CurseEnded;
    public event Action Collapsing;

    public TowerType Type => type;
    public TowerBranch Branch { get; private set; }
    public TargetingMode Mode { get; private set; }
    public int Level { get; private set; } = 1;
    public int TotalInvested { get; private set; }
    public float RangeMultiplier { get; private set; } = 1f;

    public bool IsCursed => curseRemaining > 0f;
    public float CurseRemaining => curseRemaining;
    public bool CanChooseBranch => Branch == null && Level >= type.branchLevel && type.branches != null && type.branches.Length > 0;

    public float Damage => DamageAt(Level);
    public float Range => RangeAt(Level);
    public float FireRate => FireRateAt(Level);
    public float NextLevelDamage => DamageAt(Level + 1);
    public float NextLevelRange => RangeAt(Level + 1);
    public float NextLevelFireRate => FireRateAt(Level + 1);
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
        ApplyBranchLook();
        UpdateRangeIndicator();
        AnnounceUpgrade();
    }

    public void Curse(float seconds)
    {
        if (collapsing) return;

        bool wasCursed = IsCursed;
        curseRemaining = Mathf.Max(curseRemaining, seconds);

        if (wasCursed || !IsCursed) return;

        TintCursed();
        Cursed?.Invoke();
    }

    public void Collapse()
    {
        if (collapsing) return;

        collapsing = true;
        SetSelected(false);
        Collapsing?.Invoke();
        Destroy(gameObject, collapseSeconds);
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

    private float DamageAt(int level)
    {
        float scaled = TowerStats.Damage(type.damage, level) * BranchDamageMultiplier + BranchExtraDamage;
        return scaled * Modifiers.Current.DamageMultiplier(type.damageType);
    }

    private float RangeAt(int level)
    {
        return TowerStats.Range(type.range, level) * RangeMultiplier * BranchRangeMultiplier;
    }

    private float FireRateAt(int level)
    {
        float rate = TowerStats.FireRate(type.fireRate, level) * BranchFireRateMultiplier;
        return IsCursed ? rate * CurseFireRateMultiplier : rate;
    }

    private void Update()
    {
        if (collapsing) return;

        TickCurse();

        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        Enemy target = FindTarget();
        if (target == null) return;

        Shoot(target);
        cooldown = 1f / FireRate;
    }

    private void TickCurse()
    {
        if (curseRemaining <= 0f) return;

        curseRemaining -= Time.deltaTime;
        if (curseRemaining > 0f) return;

        curseRemaining = 0f;
        RestoreColors();
        CurseEnded?.Invoke();
    }

    private void ApplyBranchLook()
    {
        SpriteRenderer body = FindBody();
        if (body == null) return;

        RestoreColors();
        tintedRenderers = null;

        if (Branch.towerSprite != null) body.sprite = Branch.towerSprite;
        body.color *= Branch.towerTint;

        if (IsCursed) TintCursed();
    }

    private SpriteRenderer FindBody()
    {
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sprite.name == "Visual") return sprite;
        }

        return null;
    }

    private void TintCursed()
    {
        if (tintedRenderers == null) CacheRenderers();

        for (int i = 0; i < tintedRenderers.Length; i++)
            tintedRenderers[i].color = originalColors[i] * cursedColor;
    }

    private void RestoreColors()
    {
        if (tintedRenderers == null) return;

        for (int i = 0; i < tintedRenderers.Length; i++)
            tintedRenderers[i].color = originalColors[i];
    }

    private void CacheRenderers()
    {
        List<SpriteRenderer> found = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>(true));
        if (rangeIndicator != null) found.RemoveAll(sprite => sprite.transform.IsChildOf(rangeIndicator.transform));

        tintedRenderers = found.ToArray();
        originalColors = Array.ConvertAll(tintedRenderers, sprite => sprite.color);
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
            DamageType = type.damageType,
            HitsAir = type.targetsAir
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
