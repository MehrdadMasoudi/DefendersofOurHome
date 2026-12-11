using System;
using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;

    private const float Width = 300f;
    private const float Height = 560f;

    private Rect panel;
    private Action pending;

    public bool Contains(Vector2 screenPosition)
    {
        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return panel.Contains(guiPosition);
    }

    private void Update()
    {
        if (pending == null) return;

        Action action = pending;
        pending = null;
        action();
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 22;

        float height = Mathf.Min(Height, Screen.height - 20f);
        panel = new Rect(Screen.width - Width - 10f, 10f, Width, height);
        GUILayout.BeginArea(panel, GUI.skin.box);

        DrawTowerButtons();
        DrawSelectedTower();

        GUILayout.EndArea();
    }

    private void DrawTowerButtons()
    {
        foreach (TowerType type in buildManager.TowerTypes)
        {
            string label = type.displayName + " (" + type.cost + ")";
            if (buildManager.Placing == type) label = "> " + label;

            GUI.enabled = economyManager.Economy.Gold >= type.cost;
            if (GUILayout.Button(label, GUILayout.Height(44f)))
            {
                TowerType chosen = type;
                pending = () => buildManager.StartPlacing(chosen);
            }
            GUI.enabled = true;
        }
    }

    private void DrawSelectedTower()
    {
        Tower tower = buildManager.SelectedTower;
        if (tower == null) return;

        GUILayout.Space(12f);
        GUILayout.Label(tower.Type.displayName + "   Level " + tower.Level);
        GUILayout.Label("Damage " + tower.Damage.ToString("0.#") + "  Range " + tower.Range.ToString("0.#") + "  Rate " + tower.FireRate.ToString("0.#"));

        if (GUILayout.Button("Target: " + tower.Mode, GUILayout.Height(44f)))
            pending = () => buildManager.CycleTargetingSelected();

        GUI.enabled = economyManager.Economy.Gold >= tower.UpgradeCost;
        if (GUILayout.Button("Upgrade (" + tower.UpgradeCost + ")", GUILayout.Height(44f)))
            pending = () => buildManager.UpgradeSelected();
        GUI.enabled = true;

        if (GUILayout.Button("Sell (+" + tower.SellValue + ")", GUILayout.Height(44f)))
            pending = () => buildManager.SellSelected();
    }
}
