using System;

public static class Announcements
{
    public static event Action<string> Raised;

    public static void Show(string message)
    {
        if (!string.IsNullOrEmpty(message)) Raised?.Invoke(message);
    }
}
