using UnityEngine;
using UnityEngine.Tilemaps;

public static class GroundPadding
{
    private const string GroundName = "Ground";
    private const int PadX = 16;
    private const int PadY = 8;

    private static readonly int[] ForestColumns = { 13, 14, 15 };
    private static readonly int[] ForestRows = { -5, -3, -2 };

    public static void Apply()
    {
        GameObject ground = GameObject.Find(GroundName);
        if (ground == null || !ground.TryGetComponent(out Tilemap map)) return;

        map.CompressBounds();
        BoundsInt area = map.cellBounds;
        TileBase[,] forest = ReadForest(map, area.zMin);

        for (int x = area.xMin - PadX; x < area.xMax + PadX; x++)
        {
            for (int y = area.yMin - PadY; y < area.yMax + PadY; y++)
            {
                bool isPainted = x >= area.xMin && x < area.xMax && y >= area.yMin && y < area.yMax;
                if (isPainted) continue;

                int column = EdgeColumn(x, y, area);
                int row = EdgeRow(x, y, area);
                map.SetTile(new Vector3Int(x, y, area.zMin), forest[column, row]);
            }
        }
    }

    private static TileBase[,] ReadForest(Tilemap map, int z)
    {
        TileBase[,] forest = new TileBase[3, 3];

        for (int column = 0; column < 3; column++)
        {
            for (int row = 0; row < 3; row++)
                forest[column, row] = map.GetTile(new Vector3Int(ForestColumns[column], ForestRows[row], z));
        }

        return forest;
    }

    private static int EdgeColumn(int x, int y, BoundsInt area)
    {
        if (y < area.yMin || y >= area.yMax) return 1;
        if (x == area.xMin - 1) return 2;

        return x == area.xMax ? 0 : 1;
    }

    private static int EdgeRow(int x, int y, BoundsInt area)
    {
        if (x < area.xMin || x >= area.xMax) return 1;
        if (y == area.yMin - 1) return 2;

        return y == area.yMax ? 0 : 1;
    }
}
