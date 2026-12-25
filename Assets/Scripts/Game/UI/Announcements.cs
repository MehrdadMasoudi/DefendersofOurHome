using System;
using UnityEngine;

public static class Announcements
{
    public static event Action<string> Raised;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState() => Raised = null;

    public static void Show(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return;
        Raised?.Invoke(message);
    }
}