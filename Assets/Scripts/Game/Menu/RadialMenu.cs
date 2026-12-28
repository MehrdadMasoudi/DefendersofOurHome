using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RadialMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private Camera worldCamera;

    [Header("Layout (canvas units at 1080p)")]
    [SerializeField] private float radius = 130f;
    [SerializeField] private float buttonSize = 88f;
    [SerializeField] private float openSeconds = 0.18f;

    [Header("Colors")]
    [SerializeField] private Color buttonColor = new Color(0.11f, 0.10f, 0.14f, 0.97f);
    [SerializeField] private Color hoverColor = new Color(0.19f, 0.17f, 0.25f, 1f);
    [SerializeField] private Color disabledColor = new Color(0.08f, 0.08f, 0.10f, 0.85f);
    [SerializeField] private Color ringColor = new Color(0.95f, 0.78f, 0.38f, 1f);
    [SerializeField] private Color badgeColor = new Color(0.95f, 0.78f, 0.38f, 1f);

    [Header("Action icons (optional)")]
    [SerializeField] private Sprite upgradeIcon;
    [SerializeField] private Sprite sellIcon;
    [SerializeField] private Sprite targetIcon;
    [SerializeField] private Sprite clearIcon;

    [Header("View (assigned by Tools > Tower Defense > Build Radial And Choice UI)")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private CanvasGroup view;
    [SerializeField] private RectTransform menuAnchor;
    [SerializeField] private RadialMenuButton buttonPrefab;
    [SerializeField] private RectTransform rangeCircle;
    [SerializeField] private Image rangeFill;
    [SerializeField] private Image rangeRing;
    [SerializeField] private RectTransform tooltip;
    [SerializeField] private TMP_Text tooltipText;

    private const float ScreenPadding = 6f;
    private const float BadgeHeight = 26f;
    private const float TopBarHeight = 104f;
    private const float ButtonSpacing = 1.1f;

    private double[] angles = new double[0];
    private float ringRadius;

    private readonly List<RadialMenuButton> buttons = new List<RadialMenuButton>();
    private List<RadialItem> items = new List<RadialItem>();
    private object context;
    private float openedAt;
    private int armed = -1;
    private int confirming = -1;

    private int Gold => economyManager.Economy.Gold;
    private bool IsHidden => Time.timeScale <= 0f || buildManager.IsChoiceOpen;

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;

        if (view == null || buttonPrefab == null)
        {
            Debug.LogError("RadialMenu has no UI. Run Tools > Tower Defense > Build Radial And Choice UI.", this);
            enabled = false;
            return;
        }

        SetVisible(false);
    }

    private void LateUpdate()
    {
        object current = CurrentContext();

        if (!ReferenceEquals(current, context))
        {
            context = current;
            openedAt = Time.unscaledTime;
            armed = -1;
            confirming = -1;
        }

        if (context == null || IsHidden)
        {
            SetVisible(false);
            return;
        }

        ReadHotkeys();

        if (!ReferenceEquals(context, CurrentContext()))
        {
            SetVisible(false);
            return;
        }

        Refresh();
    }

    private void ReadHotkeys()
    {
        List<RadialItem> current = BuildItems();

        for (int i = 0; i < current.Count; i++)
        {
            if (current[i].Hotkey == Key.None || !PointerInput.KeyPressed(current[i].Hotkey)) continue;

            Activate(i, current[i]);
            return;
        }
    }

    private object CurrentContext()
    {
        if (buildManager.OpenedSpot != null) return buildManager.OpenedSpot;
        if (buildManager.SelectedTower != null) return buildManager.SelectedTower;

        return null;
    }

    private void Refresh()
    {
        items = BuildItems();

        if (items.Count == 0)
        {
            SetVisible(false);
            return;
        }

        SetVisible(true);
        EnsureButtons(items.Count);

        float open = Mathf.Clamp01((Time.unscaledTime - openedAt) / openSeconds);
        view.alpha = open;

        Vector2 center = MenuCenter();
        FitRing(center);
        menuAnchor.position = center;

        int hovered = PointerInput.IsTouch ? armed : HoveredIndex();
        if (hovered >= items.Count) hovered = -1;

        LayoutButtons(hovered, Easing.OutBack(open));
        DrawRange(hovered >= 0 ? items[hovered].PreviewRange : 0f);

        if (hovered >= 0) DrawTooltip(TooltipFor(items[hovered]) + (PointerInput.IsTouch ? "\nTap again to confirm" : string.Empty), center);
        else if (buildManager.SelectedTower != null) DrawTooltip(TowerSummary(buildManager.SelectedTower), center);
        else DrawTooltip(string.Empty, center);
    }

    private void SetVisible(bool visible)
    {
        if (view.gameObject.activeSelf != visible) view.gameObject.SetActive(visible);
    }

    private void EnsureButtons(int count)
    {
        while (buttons.Count < count)
        {
            int index = buttons.Count;
            RadialMenuButton created = Instantiate(buttonPrefab, menuAnchor);
            created.Button.onClick.AddListener(() => Press(index));
            buttons.Add(created);
        }

        for (int i = 0; i < buttons.Count; i++)
            buttons[i].gameObject.SetActive(i < count);
    }

    private int HoveredIndex()
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (buttons[i].Hovered) return i;
        }

        return -1;
    }

    private void LayoutButtons(int hovered, float grow)
    {
        for (int i = 0; i < items.Count; i++)
        {
            RadialItem item = items[i];
            bool highlighted = i == hovered && item.Enabled;
            Color back = !item.Enabled ? disabledColor : highlighted ? hoverColor : buttonColor;
            string badge = item.NeedsConfirm && confirming == i ? "Again?" : item.Badge;

            buttons[i].Rect.sizeDelta = Vector2.one * buttonSize;
            buttons[i].Rect.anchoredPosition =
                new Vector2(RadialLayout.X(angles[i], ringRadius), RadialLayout.Y(angles[i], ringRadius)) * grow;
            buttons[i].Show(item, back, ringColor, badgeColor, highlighted, badge);
        }
    }

    private void Press(int index)
    {
        if (index >= items.Count || !ReferenceEquals(context, CurrentContext())) return;

        if (PointerInput.IsTouch && armed != index)
        {
            armed = index;
            return;
        }

        Activate(index, items[index]);
    }

    private void Activate(int index, RadialItem item)
    {
        if (!item.Enabled) return;

        if (item.NeedsConfirm && !PointerInput.IsTouch && confirming != index)
        {
            confirming = index;
            return;
        }

        armed = -1;
        confirming = -1;
        item.OnClick();
    }

    private List<RadialItem> BuildItems()
    {
        List<RadialItem> items = new List<RadialItem>();
        BuildSpot spot = buildManager.OpenedSpot;

        if (spot != null)
        {
            if (spot.IsRuined) items.Add(ClearItem(spot));
            else AddTowerChoices(items);
        }
        else if (buildManager.SelectedTower != null)
        {
            AddTowerActions(items, buildManager.SelectedTower);
        }

        return items;
    }

    private void AddTowerChoices(List<RadialItem> items)
    {
        foreach (TowerType type in buildManager.TowerTypes)
        {
            TowerType chosen = type;

            items.Add(new RadialItem
            {
                Hotkey = NumberKey(items.Count),
                HotkeyLabel = (items.Count + 1).ToString(),
                Cost = type.cost,
                PreviewRange = type.range * buildManager.OpenedSpot.RangeMultiplier,
                Label = type.displayName,
                Icon = type.icon,
                Badge = type.cost.ToString(),
                Enabled = Gold >= type.cost,
                Tooltip = type.displayName + "\n" + type.description + "\nDamage " + type.damage.ToString("0.#") +
                          "   Range " + type.range.ToString("0.#") + "   Rate " + type.fireRate.ToString("0.#") +
                          "\nDPS " + (type.damage * type.fireRate).ToString("0.#") +
                          (type.targetsAir ? "   Hits air" : "   Ground only"),
                OnClick = () => buildManager.Build(chosen)
            });
        }
    }

    private RadialItem ClearItem(BuildSpot spot)
    {
        return new RadialItem
        {
            Hotkey = Key.C,
            HotkeyLabel = "C",
            Cost = spot.ClearCost,
            Label = "Clear",
            Icon = clearIcon,
            Badge = spot.ClearCost.ToString(),
            Enabled = Gold >= spot.ClearCost,
            Tooltip = "Clear the ruins so you can build here again.",
            OnClick = () => buildManager.ClearRuins()
        };
    }

    private void AddTowerActions(List<RadialItem> items, Tower tower)
    {
        if (tower.CanChooseBranch)
        {
            foreach (TowerBranch branch in tower.Type.branches)
            {
                RadialItem item = BranchItem(branch);
                item.Hotkey = NumberKey(items.Count);
                item.HotkeyLabel = (items.Count + 1).ToString();
                item.PreviewRange = tower.Range * branch.rangeMultiplier;
                items.Add(item);
            }
        }

        items.Add(new RadialItem
        {
            Hotkey = Key.U,
            HotkeyLabel = "U",
            Cost = tower.UpgradeCost,
            PreviewRange = tower.NextLevelRange,
            Label = "Upgrade",
            Icon = upgradeIcon,
            Badge = tower.UpgradeCost.ToString(),
            Enabled = Gold >= tower.UpgradeCost,
            Tooltip = UpgradeTooltip(tower),
            OnClick = () => buildManager.UpgradeSelected()
        });

        items.Add(new RadialItem
        {
            Hotkey = Key.T,
            HotkeyLabel = "T",
            PreviewRange = tower.Range,
            Label = "Target",
            Icon = targetIcon,
            Badge = tower.Mode.ToString(),
            Tooltip = "Targeting: " + tower.Mode + "\n" + (PointerInput.IsTouch ? "Tap" : "Click") + " to switch between First, Last, Strongest and Nearest.",
            OnClick = () => buildManager.CycleTargetingSelected()
        });

        items.Add(new RadialItem
        {
            Hotkey = Key.X,
            HotkeyLabel = "X",
            NeedsConfirm = true,
            Label = "Sell",
            Icon = sellIcon,
            Badge = "+" + tower.SellValue,
            Tooltip = "Sell this tower and get back " + tower.SellValue + " gold.",
            OnClick = () => buildManager.SellSelected()
        });
    }

    private RadialItem BranchItem(TowerBranch branch)
    {
        TowerBranch chosen = branch;

        return new RadialItem
        {
            Cost = branch.cost,
            Label = branch.displayName,
            Icon = branch.icon,
            Badge = branch.cost.ToString(),
            Enabled = Gold >= branch.cost,
            Tooltip = branch.displayName + "\n" + branch.description + "\n" + BranchSummary(branch),
            OnClick = () => buildManager.ChooseBranchSelected(chosen)
        };
    }

    private static string UpgradeTooltip(Tower tower)
    {
        return "Level " + tower.Level + " > " + (tower.Level + 1) +
               "\nDamage " + tower.Damage.ToString("0.#") + " > " + tower.NextLevelDamage.ToString("0.#") +
               "\nRange " + tower.Range.ToString("0.#") + " > " + tower.NextLevelRange.ToString("0.#") +
               "\nRate " + tower.FireRate.ToString("0.#") + " > " + tower.NextLevelFireRate.ToString("0.#");
    }

    private static string BranchSummary(TowerBranch branch)
    {
        List<string> parts = new List<string>();

        if (!Mathf.Approximately(branch.damageMultiplier, 1f)) parts.Add("Damage x" + branch.damageMultiplier.ToString("0.##"));
        if (branch.extraDamage > 0f) parts.Add("+" + branch.extraDamage.ToString("0.#") + " damage");
        if (!Mathf.Approximately(branch.rangeMultiplier, 1f)) parts.Add("Range x" + branch.rangeMultiplier.ToString("0.##"));
        if (!Mathf.Approximately(branch.fireRateMultiplier, 1f)) parts.Add("Rate x" + branch.fireRateMultiplier.ToString("0.##"));
        if (branch.extraSplashRadius > 0f) parts.Add("+" + branch.extraSplashRadius.ToString("0.#") + " splash");
        if (branch.extraSlow > 0f) parts.Add("+" + Mathf.RoundToInt(branch.extraSlow * 100f) + "% slow");
        if (branch.ignoresArmor) parts.Add("Ignores armor");

        return string.Join("\n", parts);
    }

    private static Key NumberKey(int index) => index < 9 ? Key.Digit1 + index : Key.None;

    private static string TowerSummary(Tower tower)
    {
        string name = tower.Branch == null ? tower.Type.displayName : tower.Branch.displayName;

        return name + "   Level " + tower.Level +
               "\nDamage " + tower.Damage.ToString("0.#") + "   Range " + tower.Range.ToString("0.#") +
               "\nDPS " + (tower.Damage * tower.FireRate).ToString("0.#") +
               (tower.IsCursed ? "   Cursed " + Mathf.CeilToInt(tower.CurseRemaining) + "s" : string.Empty);
    }

    private string TooltipFor(RadialItem item)
    {
        int missing = item.Cost - Gold;
        return missing > 0 ? item.Tooltip + "\nNeed " + missing + " more gold" : item.Tooltip;
    }

    private void DrawRange(float range)
    {
        rangeCircle.gameObject.SetActive(range > 0f);
        if (range <= 0f) return;

        Vector3 world = MenuWorld();
        Vector3 center = worldCamera.WorldToScreenPoint(world);
        float pixels = Mathf.Abs(worldCamera.WorldToScreenPoint(world + Vector3.right * range).x - center.x);

        rangeCircle.position = new Vector2(center.x, center.y);
        rangeCircle.sizeDelta = Vector2.one * (pixels * 2f / canvas.scaleFactor);
        rangeFill.color = new Color(0.95f, 0.78f, 0.38f, 0.08f);
        rangeRing.color = new Color(ringColor.r, ringColor.g, ringColor.b, 0.85f);
    }

    private Vector3 MenuWorld() =>
        buildManager.OpenedSpot != null ? buildManager.OpenedSpot.Position : buildManager.SelectedTower.transform.position;

    private Vector2 MenuCenter() => worldCamera.WorldToScreenPoint(MenuWorld());

    private void FitRing(Vector2 center)
    {
        if (angles.Length != items.Count) angles = new double[items.Count];

        float scale = canvas.scaleFactor;
        float half = buttonSize / 2f;

        ringRadius = RadialLayout.Fit(angles, radius, buttonSize * ButtonSpacing,
            center.x / scale, center.y / scale,
            half, Screen.width / scale - half,
            half + BadgeHeight, Screen.height / scale - half - TopBarHeight);
    }

    private void DrawTooltip(string text, Vector2 center)
    {
        tooltip.gameObject.SetActive(!string.IsNullOrEmpty(text));
        if (string.IsNullOrEmpty(text)) return;

        if (tooltipText.text != text)
        {
            tooltipText.text = text;
            LayoutRebuilder.ForceRebuildLayoutImmediate(tooltip);
        }

        float scale = canvas.scaleFactor;
        float width = tooltip.rect.width * scale;
        float height = tooltip.rect.height * scale;
        float offset = (ringRadius + buttonSize * 1.1f) * scale;
        bool fitsBelow = center.y - offset - height >= ScreenPadding;

        float x = Mathf.Clamp(center.x, width / 2f + ScreenPadding, Screen.width - width / 2f - ScreenPadding);
        float top = fitsBelow ? center.y - offset : center.y + offset + height;

        tooltip.position = new Vector2(x, Mathf.Min(top, Screen.height - ScreenPadding));
    }
}