public static class GameSpeed
{
    private const int MaxLevel = 3;

    public static int Level { get; private set; } = 1;
    public static float Multiplier => Level;

    public static void Cycle()
    {
        Level = Level % MaxLevel + 1;
    }
}
