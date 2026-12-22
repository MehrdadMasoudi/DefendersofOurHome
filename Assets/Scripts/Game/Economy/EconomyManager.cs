using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    [SerializeField] private int startingGold = 150;
    [SerializeField] private int startingLives = 20;

    public Economy Economy { get; private set; }

    private void Awake()
    {
        Modifiers.Reset();

        Economy = new Economy(startingGold, startingLives);
        Economy.LivesDepleted += () => Debug.Log("Game over");
    }
}
