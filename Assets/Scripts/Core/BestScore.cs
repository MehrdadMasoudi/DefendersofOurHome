public class BestScore
{
    public int Best { get; private set; }

    public bool Submit(int score)
    {
        if (score <= Best) return false;

        Best = score;
        return true;
    }
}
