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

    private const int MaxVariantDepth = 8;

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
        EnemyType chosen = PickType(enemyType, wave);

        Enemy enemy = Instantiate(chosen.prefab);
        enemy.Initialize(chosen, wave, path, economyManager.Economy);
    }

    private static EnemyType PickType(EnemyType baseType, int currentWave)
    {
        EnemyType chosen = baseType;
        int depth = 0;

        while (chosen.variant != null
               && currentWave >= chosen.variantFromWave
               && depth++ < MaxVariantDepth)
        {
            if (Random.value < chosen.variantChance)
                chosen = chosen.variant;
            else
                break;
        }

        return chosen;
    }
}