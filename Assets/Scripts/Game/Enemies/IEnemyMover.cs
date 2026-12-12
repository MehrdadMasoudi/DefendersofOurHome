using System;

public interface IEnemyMover
{
    float Traveled { get; }
    float Progress { get; }
    float SpeedMultiplier { get; set; }

    event Action ReachedGoal;

    void SetSpeed(float speed);
    void Begin(Waypoints path);
}
