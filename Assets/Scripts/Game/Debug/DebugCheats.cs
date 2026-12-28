using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DebugCheats : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private ChoiceEventRunner choiceRunner;

    private bool Enabled => Application.isEditor || (Debug.isDebugBuild && !Application.isMobilePlatform);

    private void Start()
    {
        if (!Enabled) return;

        Transform view = UiKit.Canvas("DebugCanvas", transform, 300).transform;
        TMP_Text help = UiKit.Label(view, "F1 gold  F2 call wave  F3 kill all  F4 destroy tower  F5 curse 2  F6 +2 tanks  F7 choice event",
            20f, Color.white, new Vector2(0f, 20f), new Vector2(1800f, 30f));
        help.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        help.rectTransform.anchorMax = new Vector2(0.5f, 0f);
    }

    private void Update()
    {
        if (!Enabled) return;

        if (PointerInput.KeyPressed(Key.F1)) economyManager.Economy.AddGold(500);
        if (PointerInput.KeyPressed(Key.F2)) waveManager.RequestEarlyCall();
        if (PointerInput.KeyPressed(Key.F3)) KillAll();
        if (PointerInput.KeyPressed(Key.F4)) buildManager.DestroyTowers(1, string.Empty);
        if (PointerInput.KeyPressed(Key.F5)) buildManager.CurseTowers(2, 15f);
        if (PointerInput.KeyPressed(Key.F6)) waveManager.AddBonusEnemies(EnemyKind.Tank, 2);
        if (PointerInput.KeyPressed(Key.F7) && choiceRunner != null) choiceRunner.TriggerNow();
    }

    private static void KillAll()
    {
        var enemies = EnemyRegistry.Active;

        for (int i = enemies.Count - 1; i >= 0; i--)
            enemies[i].TakeDamage(1000000f, true);
    }
}
