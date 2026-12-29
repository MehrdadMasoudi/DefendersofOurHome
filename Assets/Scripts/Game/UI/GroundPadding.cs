using UnityEngine;
using UnityEngine.Tilemaps;

public static class GroundPadding
{
    private const string GroundName = "Ground";
    private const int PadX = 16;
    private const int PadY = 8;

    public static void Apply()
    {
        GameObject ground = GameObject.Find(GroundName);
        if (ground == null || !ground.TryGetComponent(out Tilemap map)) return;

        map.CompressBounds();
        BoundsInt area = map.cellBounds;

        for (int x = area.xMin - PadX; x < area.xMax + PadX; x++)
        {
            for (int y = area.yMin - PadY; y < area.yMax + PadY; y++)
                Extend(map, area, new Vector3Int(x, y, area.zMin));
        }
    }

    private static void Extend(Tilemap map, BoundsInt area, Vector3Int cell)
    {
        Vector3Int source = new Vector3Int(
            EdgeClamp.Cell(cell.x, area.xMin, area.size.x),
            EdgeClamp.Cell(cell.y, area.yMin, area.size.y),
            cell.z);

        if (source != cell) map.SetTile(cell, map.GetTile(source));
    }
}
