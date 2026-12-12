using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private Waypoints path;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private BuildMenu menu;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private TowerType[] towerTypes;

    [Header("Grid")]
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float pathBlockRadius = 0.75f;

    [Header("Preview")]
    [SerializeField] private SpriteRenderer preview;
    [SerializeField] private RangeIndicator previewRange;
    [SerializeField] private Color validColor = new Color(0.3f, 1f, 0.3f, 0.6f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.3f, 0.3f, 0.6f);

    private readonly Dictionary<Vector2Int, Tower> towerByCell = new Dictionary<Vector2Int, Tower>();
    private readonly Dictionary<Tower, Vector2Int> cellByTower = new Dictionary<Tower, Vector2Int>();
    private PlacementGrid grid;

    public IReadOnlyList<TowerType> TowerTypes => towerTypes;
    public TowerType Placing { get; private set; }
    public Tower SelectedTower { get; private set; }

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;

        grid = CreateGrid();
        preview.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (PointerInput.CancelPressed || PointerInput.RightClicked) Cancel();

        Vector2 screen = PointerInput.ScreenPosition;
        bool overMenu = menu != null && menu.Contains(screen);

        if (Placing != null)
            UpdatePlacing(screen, overMenu);
        else if (PointerInput.LeftClicked && !overMenu)
            Select(TowerAt(CellUnder(screen)));
    }

    public void StartPlacing(TowerType type)
    {
        Select(null);

        if (Placing == type)
        {
            StopPlacing();
            return;
        }

        Placing = type;
    }

    public bool UpgradeSelected()
    {
        if (SelectedTower == null) return false;
        if (!economyManager.Economy.TrySpend(SelectedTower.UpgradeCost)) return false;

        SelectedTower.Upgrade();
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
        Vector2Int cell = cellByTower[tower];

        economyManager.Economy.AddGold(tower.SellValue);
        grid.Free(cell.x, cell.y);
        towerByCell.Remove(cell);
        cellByTower.Remove(tower);

        Select(null);
        Destroy(tower.gameObject);
    }

    private void UpdatePlacing(Vector2 screen, bool overMenu)
    {
        preview.gameObject.SetActive(!overMenu);
        if (overMenu) return;

        Vector2Int cell = CellUnder(screen);
        bool canPlace = CanPlaceAt(cell);
        ShowPreview(cell, canPlace);

        if (PointerInput.LeftClicked && canPlace) Place(cell);
    }

    private bool CanPlaceAt(Vector2Int cell)
    {
        return grid.CanBuild(cell.x, cell.y) && economyManager.Economy.Gold >= Placing.cost;
    }

    private void Place(Vector2Int cell)
    {
        if (!economyManager.Economy.TrySpend(Placing.cost)) return;

        Vector3 position = new Vector3(grid.CenterX(cell.x), grid.CenterY(cell.y), 0f);
        Tower tower = Instantiate(Placing.prefab, position, Quaternion.identity);
        tower.Initialize(Placing);

        grid.Occupy(cell.x, cell.y);
        towerByCell[cell] = tower;
        cellByTower[tower] = cell;
    }

    private void ShowPreview(Vector2Int cell, bool valid)
    {
        preview.transform.position = new Vector3(grid.CenterX(cell.x), grid.CenterY(cell.y), 0f);
        preview.color = valid ? validColor : invalidColor;
        previewRange.SetRadius(Placing.range);
    }

    private void Cancel()
    {
        if (Placing != null) StopPlacing();
        else Select(null);
    }

    private void StopPlacing()
    {
        Placing = null;
        preview.gameObject.SetActive(false);
    }

    private void Select(Tower tower)
    {
        if (SelectedTower != null) SelectedTower.SetSelected(false);

        SelectedTower = tower;

        if (SelectedTower != null) SelectedTower.SetSelected(true);
    }

    private Tower TowerAt(Vector2Int cell)
    {
        towerByCell.TryGetValue(cell, out Tower tower);
        return tower;
    }

    private Vector2Int CellUnder(Vector2 screen)
    {
        float depth = -worldCamera.transform.position.z;
        Vector3 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
        return new Vector2Int(grid.CellX(world.x), grid.CellY(world.y));
    }

    private PlacementGrid CreateGrid()
    {
        float[] xs = new float[path.Count];
        float[] ys = new float[path.Count];

        for (int i = 0; i < path.Count; i++)
        {
            Vector3 point = path.Get(i);
            xs[i] = point.x;
            ys[i] = point.y;
        }

        return new PlacementGrid(cellSize, xs, ys, pathBlockRadius);
    }
}
