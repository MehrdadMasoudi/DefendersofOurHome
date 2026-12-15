using System;
using System.Collections.Generic;
using UnityEngine;

public class SpotMenu : MonoBehaviour
{
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float radius = 130f;

    private static readonly Vector2 ButtonSize = new Vector2(150f, 52f);

    private readonly List<Rect> rects = new List<Rect>();
    private Action pending;

    public bool Contains(Vector2 screenPosition)
    {
        if (buildManager.OpenedSpot == null) return false;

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
        if (pending == null) return;

        Action action = pending;
        pending = null;
        action();
    }

    private void OnGUI()
    {
        rects.Clear();

        BuildSpot spot = buildManager.OpenedSpot;
        if (spot == null) return;

        GUI.skin.button.fontSize = 20;
        GUI.skin.box.fontSize = 20;

        Vector3 screen = worldCamera.WorldToScreenPoint(spot.Position);
        Vector2 center = new Vector2(screen.x, Screen.height - screen.y);

        IReadOnlyList<TowerType> types = buildManager.TowerTypes;
        for (int i = 0; i < types.Count; i++)
            DrawOption(types[i], center, i, types.Count);

        Rect label = new Rect(center.x - 100f, center.y - 16f, 200f, 32f);
        GUI.Box(label, spot.Description);
        rects.Add(label);
    }

    private void DrawOption(TowerType type, Vector2 center, int index, int count)
    {
        float x = center.x + RadialLayout.X(index, count, radius);
        float y = center.y - RadialLayout.Y(index, count, radius);

        Rect rect = new Rect(x - ButtonSize.x / 2f, y - ButtonSize.y / 2f, ButtonSize.x, ButtonSize.y);
        rect.x = Mathf.Clamp(rect.x, 0f, Screen.width - rect.width);
        rect.y = Mathf.Clamp(rect.y, 0f, Screen.height - rect.height);
        rects.Add(rect);

        GUI.enabled = economyManager.Economy.Gold >= type.cost;
        if (GUI.Button(rect, type.displayName + "\n" + type.cost))
        {
            TowerType chosen = type;
            pending = () => buildManager.Build(chosen);
        }
        GUI.enabled = true;
    }
}
