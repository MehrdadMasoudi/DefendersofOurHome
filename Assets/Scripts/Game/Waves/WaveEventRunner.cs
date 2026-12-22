using UnityEngine;

public class WaveEventRunner : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private WaveSet waveSet;
    [SerializeField] private RouteSet routes;
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private EconomyManager economyManager;

    private void OnEnable()
    {
        waveManager.WaveStarted += OnWaveStarted;
    }

    private void OnDisable()
    {
        waveManager.WaveStarted -= OnWaveStarted;
    }

    private void OnWaveStarted(int wave)
    {
        if (waveSet == null || waveSet.waves == null) return;

        for (int i = 0; i < waveSet.waves.Length; i++)
        {
            WaveEventSpec[] events = waveSet.waves[i].events;
            if (events == null) continue;

            int eventWave = i + 1;

            foreach (WaveEventSpec spec in events)
            {
                if (spec.warnWavesBefore > 0 && eventWave - spec.warnWavesBefore == wave)
                    Announcements.Show(spec.warnMessage);

                if (eventWave == wave) Run(spec);
            }
        }
    }

    private void Run(WaveEventSpec spec)
    {
        Announcements.Show(spec.message);

        switch (spec.action)
        {
            case EventAction.OpenRoad:
                routes.SetActive(spec.routeId, true);
                break;
            case EventAction.CloseRoad:
                routes.SetActive(spec.routeId, false);
                break;
            case EventAction.DestroyTower:
                buildManager.DestroyTowers(spec.amount, spec.spotId);
                break;
            case EventAction.CurseTowers:
                buildManager.CurseTowers(spec.amount, spec.seconds);
                break;
            case EventAction.GiveGold:
                economyManager.Economy.AddGold(spec.amount);
                break;
        }
    }
}
