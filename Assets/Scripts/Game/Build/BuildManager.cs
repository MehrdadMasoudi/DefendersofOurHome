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

    private readonly List<BuildSpot> available = new List<BuildSpot>();
    private BuildSpot[] spots;

    public IReadOnlyList<TowerType> TowerTypes => towerTypes;
    public BuildSpot OpenedSpot { get; private set; }
    public Tower SelectedTower { get; private set; }

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;

        spots = spotsRoot.GetComponentsInChildren<BuildSpot>(true);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (PointerInput.CancelPressed || PointerInput.RightClicked) CloseAll();
        if (!PointerInput.LeftClicked) return;

        Vector2 screen = PointerInput.ScreenPosition;
        if (IsOverMenu(screen)) return;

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

        BuildSpot spot = SpotOf(tower);
        if (spot != null) spot.Free();

        Select(null);
        Destroy(tower.gameObject);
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
        available.Clear();

        foreach (BuildSpot spot in spots)
        {
            if (spot.gameObject.activeInHierarchy) available.Add(spot);
        }

        float[] xs = new float[available.Count];
        float[] ys = new float[available.Count];

        for (int i = 0; i < available.Count; i++)
        {
            xs[i] = available[i].Position.x;
            ys[i] = available[i].Position.y;
        }

        int index = SpotPicker.IndexOfNearest(world.x, world.y, xs, ys, clickRadius);
        return index < 0 ? null : available[index];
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
