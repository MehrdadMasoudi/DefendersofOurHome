using UnityEngine;

public class BonusEnemies : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private EnemyKind kind = EnemyKind.Swarm;
    [SerializeField] private int count = 5;

    public void Apply()
    {
        waveManager.AddBonusEnemies(kind, count);
    }
}
