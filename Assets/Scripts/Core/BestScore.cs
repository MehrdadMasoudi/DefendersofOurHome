public class BestScore
{
    public int Best { get; private set; }

    public BestScore(int best = 0)
    {
        Best = best;
    }

    public bool Submit(int score)
    {
        if (score <= Best) return false;

        Best = score;
        return true;
    }
}
