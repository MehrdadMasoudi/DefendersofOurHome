using System;
using UnityEngine;

public enum EventAction { Announce, OpenRoad, CloseRoad, DestroyTower, CurseTowers, GiveGold }

[Serializable]
public class WaveGroup
{
    public EnemyKind kind = EnemyKind.Grunt;
    public int sizeMin = 3;
    public int sizeMax = 3;
    public int groupsMin = 1;
    public int groupsMax = 1;
    public float startDelay;
    public float memberSpacing = 0.45f;
    public float groupGap = 4f;
    public string routeId;

    public GroupSpec ToSpec()
    {
        return new GroupSpec(kind, sizeMin, sizeMax, groupsMin, groupsMax, startDelay, memberSpacing, groupGap, routeId);
    }
}

[Serializable]
public class WaveEventSpec
{
    public EventAction action;
    public string message;
    public int warnWavesBefore;
    public string warnMessage;
    public string routeId;
    public string spotId;
    public int amount = 1;
    public float seconds = 15f;
}

[Serializable]
public class WaveEntry
{
    public string title;
    public int clearBonus = -1;
    public WaveGroup[] groups;
    public WaveEventSpec[] events;
}

[CreateAssetMenu(menuName = "Tower Defense/Wave Set")]
public class WaveSet : ScriptableObject
{
    public WaveEntry[] waves;
    public bool endlessAfter = true;
}
