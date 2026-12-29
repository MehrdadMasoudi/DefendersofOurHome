public static class EdgeClamp
{
    public static int Cell(int value, int min, int size)
    {
        if (value < min) return min;

        int max = min + size - 1;
        return value > max ? max : value;
    }
}
