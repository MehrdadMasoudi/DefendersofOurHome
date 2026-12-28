using System;

public static class RadialLayout
{
    private const float GrowStep = 10f;
    private const float MaxGrow = 2.5f;

    public static float Fit(double[] angles, float radius, float spacing,
        float x, float y, float minX, float maxX, float minY, float maxY)
    {
        int count = angles.Length;

        for (float r = radius; r <= radius * MaxGrow; r += GrowStep)
        {
            bool[] open = new bool[360];
            int total = 0;

            for (int degree = 0; degree < 360; degree++)
            {
                double px = x + r * Math.Cos(degree * Math.PI / 180.0);
                double py = y + r * Math.Sin(degree * Math.PI / 180.0);
                open[degree] = px >= minX && px <= maxX && py >= minY && py <= maxY;
                if (open[degree]) total++;
            }

            if (total == 360)
            {
                Circle(angles);
                return r;
            }

            LongestRun(open, out int start, out int length);
            if (length == 0) continue;

            if (count == 1)
            {
                angles[0] = start + (length - 1) / 2.0;
                return r;
            }

            double step = (length - 1.0) / (count - 1);
            if (2.0 * r * Math.Sin(step * Math.PI / 360.0) < spacing) continue;

            for (int i = 0; i < count; i++)
                angles[i] = start + length - 1 - i * step;

            return r;
        }

        Circle(angles);
        return radius;
    }

    public static float X(double angle, float radius) => radius * (float)Math.Cos(angle * Math.PI / 180.0);

    public static float Y(double angle, float radius) => radius * (float)Math.Sin(angle * Math.PI / 180.0);

    private static void Circle(double[] angles)
    {
        for (int i = 0; i < angles.Length; i++)
            angles[i] = 90.0 - i * 360.0 / angles.Length;
    }

    private static void LongestRun(bool[] open, out int start, out int length)
    {
        start = 0;
        length = 0;
        int run = 0;

        for (int i = 0; i < open.Length * 2; i++)
        {
            run = open[i % open.Length] ? run + 1 : 0;
            if (run <= length || run > open.Length) continue;

            length = run;
            start = (i - run + 1) % open.Length;
        }
    }
}
