using UnityEngine;

public class DebugCheats : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private ChoiceEventRunner choiceRunner;

    private bool Enabled => Application.isEditor || Debug.isDebugBuild;

#if ENABLE_LEGACY_INPUT_MANAGER
    private void Update()
    {
        if (!Enabled) return;

        if (Input.GetKeyDown(KeyCode.F1)) economyManager.Economy.AddGold(500);
        if (Input.GetKeyDown(KeyCode.F2)) waveManager.RequestEarlyCall();
        if (Input.GetKeyDown(KeyCode.F3)) KillAll();
        if (Input.GetKeyDown(KeyCode.F4)) buildManager.DestroyTowers(1, string.Empty);
        if (Input.GetKeyDown(KeyCode.F5)) buildManager.CurseTowers(2, 15f);
        if (Input.GetKeyDown(KeyCode.F6)) waveManager.AddBonusEnemies(EnemyKind.Tank, 2);
        if (Input.GetKeyDown(KeyCode.F7) && choiceRunner != null) choiceRunner.TriggerNow();
    }
#endif

    private void OnGUI()
    {
        if (!Enabled) return;

        GUI.skin.label.fontSize = 16;
        GUI.Label(new Rect(10f, Screen.height - 30f, 1000f, 26f),
            "F1 gold  F2 call wave  F3 kill all  F4 destroy tower  F5 curse 2  F6 +2 tanks  F7 choice event");
    }

    private static void KillAll()
    {
        var enemies = EnemyRegistry.Active;

        for (int i = enemies.Count - 1; i >= 0; i--)
            enemies[i].TakeDamage(1000000f, true);
    }
}
