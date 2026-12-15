using System;
using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;

    private const float Width = 300f;
    private const float Height = 330f;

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

        panel = new Rect(Screen.width - Width - 10f, 10f, Width, Height);
        GUILayout.BeginArea(panel, GUI.skin.box);

        GUILayout.Label(tower.Type.displayName + "   Level " + tower.Level);
        GUILayout.Label("Damage " + tower.Damage.ToString("0.#") + "  Range " + tower.Range.ToString("0.#") + "  Rate " + tower.FireRate.ToString("0.#"));

        if (GUILayout.Button("Target: " + tower.Mode, GUILayout.Height(48f)))
            pending = () => buildManager.CycleTargetingSelected();

        GUI.enabled = economyManager.Economy.Gold >= tower.UpgradeCost;
        if (GUILayout.Button("Upgrade (" + tower.UpgradeCost + ")", GUILayout.Height(48f)))
            pending = () => buildManager.UpgradeSelected();
        GUI.enabled = true;

        if (GUILayout.Button("Sell (+" + tower.SellValue + ")", GUILayout.Height(48f)))
            pending = () => buildManager.SellSelected();

        GUILayout.EndArea();
    }
}
