using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private ChoicePanel choicePanel;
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

    public bool HasSelection => OpenedSpot != null || SelectedTower != null;
    public bool IsChoiceOpen => choicePanel != null && choicePanel.IsOpen;

    public int TowerCount => CountSpots(spot => spot.Tower != null);
    public int EmptySpotCount => CountSpots(spot => spot.Tower == null && !spot.IsRuined);

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;

        spots = spotsRoot.GetComponentsInChildren<BuildSpot>(true);
        spotX = new float[spots.Length];
        spotY = new float[spots.Length];

        WarnAboutCrowdedSpots();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (IsChoiceOpen) return;
        if (OpenedSpot != null && !OpenedSpot.IsAvailable) OpenedSpot = null;

        if (PointerInput.CancelPressed || PointerInput.RightClicked) CloseAll();

        Vector2 screen = PointerInput.ScreenPosition;
        bool overMenu = PointerInput.IsOverUI(screen);

        UpdateHover(screen, overMenu);

        if (!PointerInput.Pressed || overMenu) return;

        Click(WorldPoint(screen));
    }

    public bool Build(TowerType type)
    {
        if (OpenedSpot == null || OpenedSpot.IsRuined) return false;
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

    public bool ClearRuins()
    {
        if (OpenedSpot == null || !OpenedSpot.IsRuined) return false;
        if (!economyManager.Economy.TrySpend(OpenedSpot.ClearCost)) return false;

        OpenedSpot.ClearRuins();
        OpenedSpot = null;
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

    public void DestroyTowers(int count, string spotId)
    {
        List<BuildSpot> candidates = SpotsWithTowers(spotId, false);

        for (int i = 0; i < count && candidates.Count > 0; i++)
        {
            int index = Random.Range(0, candidates.Count);
            Collapse(candidates[index]);
            candidates.RemoveAt(index);
        }
    }

    public void CurseTowers(int count, float seconds)
    {
        List<BuildSpot> candidates = SpotsWithTowers(string.Empty, true);

        for (int i = 0; i < count && candidates.Count > 0; i++)
        {
            int index = Random.Range(0, candidates.Count);
            candidates[index].Tower.Curse(seconds);
            candidates.RemoveAt(index);
        }
    }

    public void DisableSpots(int count)
    {
        List<BuildSpot> candidates = new List<BuildSpot>();

        foreach (BuildSpot spot in spots)
        {
            if (spot.IsAvailable && spot.Tower == null && !spot.IsRuined) candidates.Add(spot);
        }

        for (int i = 0; i < count && candidates.Count > 0; i++)
        {
            int index = Random.Range(0, candidates.Count);
            candidates[index].gameObject.SetActive(false);
            candidates.RemoveAt(index);
        }
    }

    private int CountSpots(System.Func<BuildSpot, bool> predicate)
    {
        int count = 0;

        foreach (BuildSpot spot in spots)
        {
            if (spot.IsAvailable && predicate(spot)) count++;
        }

        return count;
    }

    private List<BuildSpot> SpotsWithTowers(string spotId, bool skipCursed)
    {
        List<BuildSpot> result = new List<BuildSpot>();

        foreach (BuildSpot spot in spots)
        {
            if (spot.Tower == null) continue;
            if (skipCursed && spot.Tower.IsCursed) continue;
            if (!string.IsNullOrEmpty(spotId) && spot.Id != spotId) continue;

            result.Add(spot);
        }

        return result;
    }

    private void Collapse(BuildSpot spot)
    {
        Tower tower = spot.Tower;
        if (SelectedTower == tower) Select(null);

        FeelEvents.RaiseTowerDestroyed(tower.transform.position);
        spot.Ruin();
        tower.Collapse();
    }

    private void UpdateHover(Vector2 screen, bool overMenu)
    {
        bool canHover = !PointerInput.IsTouch && !overMenu && OpenedSpot == null;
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

        if (spot.Tower != null) Select(spot.Tower);
        else OpenedSpot = spot;
    }

    private BuildSpot NearestAvailableSpot(Vector3 world)
    {
        for (int i = 0; i < spots.Length; i++)
        {
            bool active = spots[i].IsAvailable;
            spotX[i] = active ? spots[i].Position.x : float.MaxValue;
            spotY[i] = active ? spots[i].Position.y : float.MaxValue;
        }

        int index = SpotPicker.IndexOfNearest(world.x, world.y, spotX, spotY, clickRadius);
        return index < 0 ? null : spots[index];
    }

    private void WarnAboutCrowdedSpots()
    {
        for (int i = 0; i < spots.Length; i++)
        {
            for (int j = i + 1; j < spots.Length; j++)
            {
                if (Vector2.Distance(spots[i].Position, spots[j].Position) >= clickRadius) continue;

                Debug.LogWarning("Build spots '" + spots[i].name + "' and '" + spots[j].name +
                                 "' are closer than the click radius, so only one of them can be used.", spots[j]);
            }
        }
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
