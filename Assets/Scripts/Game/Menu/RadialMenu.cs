using System;
using System.Collections.Generic;
using UnityEngine;

public class RadialMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private Camera worldCamera;

    [Header("Layout (pixels at 1080p)")]
    [SerializeField] private float radius = 130f;
    [SerializeField] private float buttonSize = 88f;
    [SerializeField] private float openSeconds = 0.18f;

    [Header("Colors")]
    [SerializeField] private Color buttonColor = new Color(0.17f, 0.23f, 0.33f, 0.95f);
    [SerializeField] private Color hoverColor = new Color(0.30f, 0.45f, 0.75f, 1f);
    [SerializeField] private Color disabledColor = new Color(0.25f, 0.25f, 0.28f, 0.8f);
    [SerializeField] private Color centerColor = new Color(0.08f, 0.1f, 0.15f, 0.95f);
    [SerializeField] private Color ringColor = new Color(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private Color badgeColor = new Color(1f, 0.9f, 0.4f);

    [Header("Action icons (optional)")]
    [SerializeField] private Sprite upgradeIcon;
    [SerializeField] private Sprite sellIcon;
    [SerializeField] private Sprite targetIcon;
    [SerializeField] private Sprite clearIcon;

    private readonly List<Rect> rects = new List<Rect>();
    private GUIStyle labelStyle;
    private GUIStyle badgeStyle;
    private GUIStyle centerStyle;
    private GUIStyle tipStyle;
    private GUISkin cachedSkin;
    private object context;
    private Action pending;
    private float openedAt;
    private int openedFrame;
    private int armed = -1;

    private int Gold => economyManager.Economy.Gold;

    public bool Contains(Vector2 screenPosition)
    {
        if (context == null) return false;

        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);

        foreach (Rect rect in rects)
        {
            if (rect.Contains(guiPosition)) return true;
        }

        return false;
    }

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;
    }

    private void Update()
    {
        object current = CurrentContext();

        if (!ReferenceEquals(current, context))
        {
            context = current;
            openedAt = Time.unscaledTime;
            openedFrame = Time.frameCount;
            armed = -1;
        }

        if (pending == null) return;

        Action action = pending;
        pending = null;
        action();
    }

    private object CurrentContext()
    {
        if (buildManager.OpenedSpot != null) return buildManager.OpenedSpot;
        if (buildManager.SelectedTower != null) return buildManager.SelectedTower;

        return null;
    }

    private void OnGUI()
    {
        rects.Clear();

        if (context == null) return;
        if (GUI.skin == null) return;   // skin not ready yet on first frame

        CreateStyles();

        float scale = Mathf.Clamp(Screen.height / 1080f, 0.8f, 2f);
        float open = Mathf.Clamp01((Time.unscaledTime - openedAt) / openSeconds);
        float grow = Easing.OutBack(open);

        List<RadialItem> items = BuildItems();
        if (items.Count == 0) return;

        Vector2 center = MenuCenter(scale);
        int hovered = PointerInput.IsTouch ? armed : HoveredIndex(items.Count, center, scale, grow);
        if (hovered >= items.Count) hovered = -1;

        GUI.color = new Color(1f, 1f, 1f, open);

        for (int i = 0; i < items.Count; i++)
            DrawItem(i, items[i], ItemRect(i, items.Count, center, scale, grow), i == hovered, scale);

        if (hovered >= 0) DrawTooltip(items[hovered], center, scale);

        GUI.color = Color.white;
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
                Label = type.displayName,
                Icon = type.icon,
                Badge = type.cost.ToString(),
                Enabled = Gold >= type.cost,
                Tooltip = type.displayName + "\n" + type.description + "\nDamage " + type.damage.ToString("0.#") +
                          "   Range " + type.range.ToString("0.#") + "   Rate " + type.fireRate.ToString("0.#"),
                OnClick = () => buildManager.Build(chosen)
            });
        }
    }

    private RadialItem ClearItem(BuildSpot spot)
    {
        return new RadialItem
        {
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
                items.Add(BranchItem(branch));
        }

        items.Add(new RadialItem
        {
            Label = "Upgrade",
            Icon = upgradeIcon,
            Badge = tower.UpgradeCost.ToString(),
            Enabled = Gold >= tower.UpgradeCost,
            Tooltip = UpgradeTooltip(tower),
            OnClick = () => buildManager.UpgradeSelected()
        });

        items.Add(new RadialItem
        {
            Label = "Target",
            Icon = targetIcon,
            Badge = tower.Mode.ToString(),
            Tooltip = "Targeting: " + tower.Mode + "\nClick to switch between First, Last, Strongest and Nearest.",
            OnClick = () => buildManager.CycleTargetingSelected()
        });

        items.Add(new RadialItem
        {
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

    private Vector2 MenuCenter(float scale)
    {
        Vector3 world = buildManager.OpenedSpot != null ? buildManager.OpenedSpot.Position : buildManager.SelectedTower.transform.position;
        Vector3 screen = worldCamera.WorldToScreenPoint(world);

        float margin = (radius + buttonSize) * scale;
        float x = Mathf.Clamp(screen.x, margin, Screen.width - margin);
        float y = Mathf.Clamp(Screen.height - screen.y, margin, Screen.height - margin);

        return new Vector2(x, y);
    }

    private Rect ItemRect(int index, int count, Vector2 center, float scale, float grow)
    {
        float size = buttonSize * scale;
        float x = center.x + RadialLayout.X(index, count, radius * scale) * grow;
        float y = center.y - RadialLayout.Y(index, count, radius * scale) * grow;

        return new Rect(x - size / 2f, y - size / 2f, size, size);
    }

    private int HoveredIndex(int count, Vector2 center, float scale, float grow)
    {
        Vector2 mouse = GuiInput.MousePosition;

        for (int i = 0; i < count; i++)
        {
            if (ItemRect(i, count, center, scale, grow).Contains(mouse)) return i;
        }

        return -1;
    }

    private void DrawItem(int index, RadialItem item, Rect rect, bool hovered, float scale)
    {
        float badgeHeight = 26f * scale;
        rects.Add(new Rect(rect.x, rect.y, rect.width, rect.height + badgeHeight));

        if (Event.current.type == EventType.Repaint) Paint(item, rect, hovered && item.Enabled, scale, badgeHeight);

        if (GuiInput.Button(rect, GUIContent.none, GUIStyle.none)) Press(index, item);
    }

    private void Press(int index, RadialItem item)
    {
        if (Time.frameCount == openedFrame || !ReferenceEquals(context, CurrentContext())) return;

        if (PointerInput.IsTouch && armed != index)
        {
            armed = index;
            return;
        }

        if (!item.Enabled) return;

        armed = -1;
        pending = item.OnClick;
    }

    private void Paint(RadialItem item, Rect rect, bool hovered, float scale, float badgeHeight)
    {
        float alpha = GUI.color.a;
        Rect disc = hovered ? Inflate(rect, 1.12f) : rect;
        Color back = !item.Enabled ? disabledColor : hovered ? hoverColor : buttonColor;

        GUI.color = new Color(back.r, back.g, back.b, back.a * alpha);
        GUI.DrawTexture(disc, MenuGraphics.Circle);

        if (hovered)
        {
            GUI.color = new Color(ringColor.r, ringColor.g, ringColor.b, alpha);
            GUI.DrawTexture(disc, MenuGraphics.Ring);
        }

        float iconAlpha = item.Enabled ? alpha : alpha * 0.4f;
        GUI.color = new Color(item.Tint.r, item.Tint.g, item.Tint.b, iconAlpha);

        if (item.Icon != null) MenuGraphics.DrawSprite(Inflate(disc, 0.62f), item.Icon);
        else DrawLabel(item.Label, disc, scale, iconAlpha);

        DrawBadge(item.Badge, rect, scale, badgeHeight, alpha);

        GUI.color = new Color(1f, 1f, 1f, alpha);
    }

    private void DrawLabel(string text, Rect disc, float scale, float alpha)
    {
        labelStyle.fontSize = Mathf.RoundToInt(15f * scale);
        GUI.color = new Color(1f, 1f, 1f, alpha);
        GUI.Label(disc, text, labelStyle);
    }

    private void DrawBadge(string text, Rect rect, float scale, float height, float alpha)
    {
        if (string.IsNullOrEmpty(text)) return;

        // Clone so we never mutate the cached style's font/state.
        GUIStyle badge = new GUIStyle(badgeStyle);
        badge.fontSize = Mathf.RoundToInt(17f * scale);
        badge.normal.textColor = new Color(badgeColor.r, badgeColor.g, badgeColor.b, alpha);

        GUI.color = new Color(1f, 1f, 1f, alpha);
        GUI.Label(new Rect(rect.x - 12f * scale, rect.yMax - 2f * scale,
                           rect.width + 24f * scale, height), text, badge);
    }

    private void DrawTooltip(RadialItem item, Vector2 center, float scale)
    {
        if (string.IsNullOrEmpty(item.Tooltip)) return;

        tipStyle.fontSize = Mathf.RoundToInt(18f * scale);

        float width = 300f * scale;
        float height = tipStyle.CalcHeight(new GUIContent(item.Tooltip), width) + 12f * scale;
        float x = Mathf.Clamp(center.x - width / 2f, 6f, Screen.width - width - 6f);
        float y = center.y + (radius + buttonSize * 1.1f) * scale;
        y = Mathf.Clamp(y, 6f, Screen.height - height - 6f);

        Rect rect = new Rect(x, y, width, height);
        rects.Add(rect);

        if (Event.current.type == EventType.Repaint) GUI.Box(rect, item.Tooltip, tipStyle);
    }

    private static Rect Inflate(Rect rect, float factor)
    {
        float width = rect.width * factor;
        float height = rect.height * factor;

        return new Rect(rect.center.x - width / 2f, rect.center.y - height / 2f, width, height);
    }

    private void CreateStyles()
    {
        // Rebuild if never built, or if the active skin changed (first-play skin
        // can differ from the real skin once it finishes loading).
        if (labelStyle != null && ReferenceEquals(cachedSkin, GUI.skin)) return;

        cachedSkin = GUI.skin;

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontStyle = FontStyle.Bold
        };
        badgeStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperCenter,
            fontStyle = FontStyle.Bold
        };
        centerStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontStyle = FontStyle.Bold
        };
        tipStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.UpperLeft,
            wordWrap = true
        };
    }
}