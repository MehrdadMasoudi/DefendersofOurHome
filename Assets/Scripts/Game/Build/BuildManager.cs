using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private BuildMenu buildMenu;
    [SerializeField] private SpotMenu spotMenu;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private Transform spotsRoot;
    [SerializeField] private TowerType[] towerTypes;
    [SerializeField] private float clickRadius = 0.7f;

    private BuildSpot[] spots;
    private BuildSpot hoveredSpot;
    private float[] spotX;
    private float[] spotY;

    public IReadOnlyList<TowerType> TowerTypes => towerTypes;
    public BuildSpot OpenedSpot { get; private set; }
    public Tower SelectedTower { get; private set; }

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;

        spots = spotsRoot.GetComponentsInChildren<BuildSpot>(true);
        spotX = new float[spots.Length];
        spotY = new float[spots.Length];
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (PointerInput.CancelPressed || PointerInput.RightClicked) CloseAll();

        Vector2 screen = PointerInput.ScreenPosition;
        bool overMenu = IsOverMenu(screen);

        UpdateHover(screen, overMenu);

        if (!PointerInput.LeftClicked || overMenu) return;

        Click(WorldPoint(screen));
    }

    public bool Build(TowerType type)
    {
        if (OpenedSpot == null) return false;
        if (!economyManager.Economy.TrySpend(type.cost)) return false;

        BuildSpot spot = OpenedSpot;
        Tower tower = Instantiate(type.prefab, spot.Position, Quaternion.identity);
        tower.Initialize(type);
        tower.SetRangeMultiplier(spot.RangeMultiplier);
        spot.Occupy(tower);

        OpenedSpot = null;
        Select(tower);

        FeelEvents.RaiseTowerBuilt(tower);
        return true;
    }

    public bool UpgradeSelected()
    {
        if (SelectedTower == null) return false;
        if (!economyManager.Economy.TrySpend(SelectedTower.UpgradeCost)) return false;

        SelectedTower.Upgrade();
        return true;
    }

    public bool ChooseBranchSelected(TowerBranch branch)
    {
        if (SelectedTower == null || !SelectedTower.CanChooseBranch) return false;
        if (!economyManager.Economy.TrySpend(branch.cost)) return false;

        SelectedTower.ChooseBranch(branch);
        return true;
    }

    public void CycleTargetingSelected()
    {
        if (SelectedTower != null) SelectedTower.CycleMode();
    }

    public void SellSelected()
    {
        if (SelectedTower == null) return;

        Tower tower = SelectedTower;
        economyManager.Economy.AddGold(tower.SellValue);
        FeelEvents.RaiseTowerSold(tower.transform.position);

        BuildSpot spot = SpotOf(tower);
        if (spot != null) spot.Free();

        Select(null);
        Destroy(tower.gameObject);
    }

    private void UpdateHover(Vector2 screen, bool overMenu)
    {
        bool canHover = !overMenu && OpenedSpot == null;
        BuildSpot spot = canHover ? NearestAvailableSpot(WorldPoint(screen)) : null;

        if (spot == hoveredSpot) return;

        if (hoveredSpot != null) hoveredSpot.SetHovered(false);

        hoveredSpot = spot;

        if (hoveredSpot != null) hoveredSpot.SetHovered(true);
    }

    private void Click(Vector3 world)
    {
        CloseAll();

        BuildSpot spot = NearestAvailableSpot(world);
        if (spot == null) return;

        if (spot.Tower == null) OpenedSpot = spot;
        else Select(spot.Tower);
    }

    private BuildSpot NearestAvailableSpot(Vector3 world)
    {
        for (int i = 0; i < spots.Length; i++)
        {
            bool active = spots[i].gameObject.activeInHierarchy;
            spotX[i] = active ? spots[i].Position.x : float.MaxValue;
            spotY[i] = active ? spots[i].Position.y : float.MaxValue;
        }

        int index = SpotPicker.IndexOfNearest(world.x, world.y, spotX, spotY, clickRadius);
        return index < 0 ? null : spots[index];
    }

    private void CloseAll()
    {
        OpenedSpot = null;
        Select(null);
    }

    private void Select(Tower tower)
    {
        if (SelectedTower != null) SelectedTower.SetSelected(false);

        SelectedTower = tower;

        if (SelectedTower != null) SelectedTower.SetSelected(true);
    }

    private bool IsOverMenu(Vector2 screen)
    {
        return buildMenu.Contains(screen) || spotMenu.Contains(screen);
    }

    private BuildSpot SpotOf(Tower tower)
    {
        foreach (BuildSpot spot in spots)
        {
            if (spot.Tower == tower) return spot;
        }

        return null;
    }

    private Vector3 WorldPoint(Vector2 screen)
    {
        float depth = -worldCamera.transform.position.z;
        return worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
    }
}
