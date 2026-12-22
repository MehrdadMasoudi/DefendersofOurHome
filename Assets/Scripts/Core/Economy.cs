using System;

public class Economy
{
    public int Gold { get; private set; }
    public int Lives { get; private set; }

    public event Action<int> GoldChanged;
    public event Action<int> LivesChanged;
    public event Action LivesDepleted;

    public Economy(int startingGold, int startingLives)
    {
        Gold = startingGold;
        Lives = startingLives;
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        GoldChanged?.Invoke(Gold);
    }

    public bool TrySpend(int amount)
    {
        if (amount > Gold) return false;

        Gold -= amount;
        GoldChanged?.Invoke(Gold);
        return true;
    }

    public int SpendUpTo(int amount)
    {
        int spent = Math.Max(0, Math.Min(amount, Gold));

        Gold -= spent;
        GoldChanged?.Invoke(Gold);
        return spent;
    }

    public void AddLives(int amount)
    {
        if (Lives <= 0 || amount <= 0) return;

        Lives += amount;
        LivesChanged?.Invoke(Lives);
    }

    public void LoseLives(int amount)
    {
        if (Lives <= 0) return;

        Lives = Math.Max(0, Lives - amount);
        LivesChanged?.Invoke(Lives);

        if (Lives == 0) LivesDepleted?.Invoke();
    }
}
