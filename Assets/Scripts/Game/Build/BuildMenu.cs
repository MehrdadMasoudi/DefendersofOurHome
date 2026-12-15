using System;
using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;

    private const float Width = 300f;

    private Rect panel;
    private Action pending;

    public bool Contains(Vector2 screenPosition)
    {
        if (buildManager.SelectedTower == null) return false;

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
        Tower tower = buildManager.SelectedTower;
        if (tower == null) return;

        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 22;

        float height = 330f + (tower.CanChooseBranch ? 150f : 0f) + (tower.Branch != null ? 36f : 0f);
        panel = new Rect(Screen.width - Width - 10f, 10f, Width, Mathf.Min(height, Screen.height - 20f));
        GUILayout.BeginArea(panel, GUI.skin.box);

        GUILayout.Label(tower.Type.displayName + "   Level " + tower.Level);
        if (tower.Branch != null) GUILayout.Label(tower.Branch.displayName);

        GUILayout.Label("Damage " + tower.Damage.ToString("0.#") + "  Range " + tower.Range.ToString("0.#") + "  Rate " + tower.FireRate.ToString("0.#"));

        if (GUILayout.Button("Target: " + tower.Mode, GUILayout.Height(48f)))
            pending = () => buildManager.CycleTargetingSelected();

        if (tower.CanChooseBranch) DrawBranches(tower);

        GUI.enabled = economyManager.Economy.Gold >= tower.UpgradeCost;
        if (GUILayout.Button("Upgrade (" + tower.UpgradeCost + ")", GUILayout.Height(48f)))
            pending = () => buildManager.UpgradeSelected();
        GUI.enabled = true;

        if (GUILayout.Button("Sell (+" + tower.SellValue + ")", GUILayout.Height(48f)))
            pending = () => buildManager.SellSelected();

        GUILayout.EndArea();
    }

    private void DrawBranches(Tower tower)
    {
        GUILayout.Label("Specialize:");

        foreach (TowerBranch branch in tower.Type.branches)
        {
            GUI.enabled = economyManager.Economy.Gold >= branch.cost;
            if (GUILayout.Button(branch.displayName + " (" + branch.cost + ")", GUILayout.Height(44f)))
            {
                TowerBranch chosen = branch;
                pending = () => buildManager.ChooseBranchSelected(chosen);
            }
            GUI.enabled = true;
        }
    }
}
