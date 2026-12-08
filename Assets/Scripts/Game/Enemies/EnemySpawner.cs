using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyType enemyType;
    [SerializeField] private Waypoints path;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private int wave = 1;
    [SerializeField] private int enemyCount = 10;
    [SerializeField] private float spawnInterval = 1.2f;

    private IEnumerator Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Spawn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void Spawn()
    {
        Enemy enemy = Instantiate(enemyType.prefab);
        enemy.Initialize(enemyType, wave, path, economyManager.Economy);
    }
}
