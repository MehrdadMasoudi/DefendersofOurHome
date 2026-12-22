using UnityEngine;

public static class Modifiers
{
    public static RunModifiers Current { get; private set; } = new RunModifiers();

    public static void Reset()
    {
        Current = new RunModifiers();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnStart()
    {
        Reset();
    }
}
