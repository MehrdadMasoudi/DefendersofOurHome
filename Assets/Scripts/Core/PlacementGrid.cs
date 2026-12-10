using System;
using System.Collections.Generic;

public class PlacementGrid
{
    private readonly float cellSize;
    private readonly float[] pathX;
    private readonly float[] pathY;
    private readonly float blockRadius;
    private readonly HashSet<long> occupied = new HashSet<long>();

    public PlacementGrid(float cellSize, float[] pathX, float[] pathY, float blockRadius)
    {
        if (pathX.Length != pathY.Length)
            throw new ArgumentException("Path coordinates must have the same length.");

        this.cellSize = cellSize;
        this.pathX = pathX;
        this.pathY = pathY;
        this.blockRadius = blockRadius;
    }

    public int CellX(float worldX)
    {
        return (int)Math.Floor(worldX / cellSize);
    }

    public int CellY(float worldY)
    {
        return (int)Math.Floor(worldY / cellSize);
    }

    public float CenterX(int cellX)
    {
        return (cellX + 0.5f) * cellSize;
    }

    public float CenterY(int cellY)
    {
        return (cellY + 0.5f) * cellSize;
    }

    public bool CanBuild(int cellX, int cellY)
    {
        return !occupied.Contains(Key(cellX, cellY)) && !IsOnPath(CenterX(cellX), CenterY(cellY));
    }

    public void Occupy(int cellX, int cellY)
    {
        occupied.Add(Key(cellX, cellY));
    }

    public void Free(int cellX, int cellY)
    {
        occupied.Remove(Key(cellX, cellY));
    }

    private bool IsOnPath(float x, float y)
    {
        for (int i = 1; i < pathX.Length; i++)
        {
            if (DistanceToSegment(x, y, pathX[i - 1], pathY[i - 1], pathX[i], pathY[i]) < blockRadius)
                return true;
        }

        return false;
    }

    private static long Key(int cellX, int cellY)
    {
        return ((long)cellX << 32) | (uint)cellY;
    }

    private static float DistanceToSegment(float px, float py, float ax, float ay, float bx, float by)
    {
        float dx = bx - ax;
        float dy = by - ay;
        float lengthSquared = dx * dx + dy * dy;

        float t = lengthSquared == 0f ? 0f : ((px - ax) * dx + (py - ay) * dy) / lengthSquared;
        t = Math.Max(0f, Math.Min(1f, t));

        float cx = ax + dx * t - px;
        float cy = ay + dy * t - py;
        return (float)Math.Sqrt(cx * cx + cy * cy);
    }
}
