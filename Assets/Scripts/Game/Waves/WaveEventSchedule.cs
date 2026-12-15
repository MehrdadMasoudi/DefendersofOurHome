using System;
using UnityEngine;
using UnityEngine.Events;

public class WaveEventSchedule : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        public int wave;
        public int telegraphWaves = 1;
        public string telegraphMessage;
        public UnityEvent onTelegraph;
        public string message;
        public UnityEvent onWave;
    }

    [SerializeField] private WaveManager waveManager;
    [SerializeField] private Entry[] entries;

    public event Action<string> Announced;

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
        foreach (Entry entry in entries)
        {
            if (entry.telegraphWaves > 0 && entry.wave - entry.telegraphWaves == wave)
                Fire(entry.telegraphMessage, entry.onTelegraph);

            if (entry.wave == wave)
                Fire(entry.message, entry.onWave);
        }
    }

    private void Fire(string message, UnityEvent action)
    {
        if (!string.IsNullOrEmpty(message)) Announced?.Invoke(message);
        if (action != null) action.Invoke();
    }
}
