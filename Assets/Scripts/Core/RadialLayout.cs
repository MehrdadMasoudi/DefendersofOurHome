using System;

public static class RadialLayout
{
    public static float X(int index, int count, float radius)
    {
        return radius * (float)Math.Cos(Angle(index, count));
    }

    public static float Y(int index, int count, float radius)
    {
        return radius * (float)Math.Sin(Angle(index, count));
    }

    private static double Angle(int index, int count)
    {
        return (90.0 - index * 360.0 / count) * Math.PI / 180.0;
    }
}
