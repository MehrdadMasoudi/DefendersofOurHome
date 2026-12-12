using System;
using UnityEngine;

public class PathFollower : MonoBehaviour, IEnemyMover
{
    [SerializeField] private float speed = 1f;

    private Waypoints path;
    private int nextIndex;
    private bool arrived;
    private float totalLength;

    public float SpeedMultiplier { get; set; } = 1f;
    public float Traveled { get; private set; }
    public float Progress => totalLength > 0f ? Mathf.Min(1f, Traveled / totalLength) : 0f;

    public event Action ReachedGoal;

    private bool IsMoving => path != null && !arrived;

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void Begin(Waypoints newPath)
    {
        path = newPath;
        transform.position = path.Get(0);
        nextIndex = 1;
        Traveled = 0f;
        arrived = false;
        totalLength = MeasurePath();
    }

    private void Update()
    {
        if (!IsMoving) return;

        Move(speed * SpeedMultiplier * Time.deltaTime);

        if (HasFinishedPath()) Arrive();
    }

    private float MeasurePath()
    {
        float length = 0f;

        for (int i = 1; i < path.Count; i++)
            length += Vector3.Distance(path.Get(i - 1), path.Get(i));

        return length;
    }

    private void Move(float distance)
    {
        while (distance > 0f && !HasFinishedPath())
        {
            float remaining = DistanceToNextWaypoint();

            if (distance < remaining)
            {
                StepTowardNextWaypoint(distance);
                return;
            }

            SnapToNextWaypoint(remaining);
            distance -= remaining;
        }
    }

    private void StepTowardNextWaypoint(float distance)
    {
        transform.position = Vector3.MoveTowards(transform.position, NextWaypoint(), distance);
        Traveled += distance;
    }

    private void SnapToNextWaypoint(float distance)
    {
        transform.position = NextWaypoint();
        Traveled += distance;
        nextIndex++;
    }

    private Vector3 NextWaypoint()
    {
        return path.Get(nextIndex);
    }

    private float DistanceToNextWaypoint()
    {
        return Vector3.Distance(transform.position, NextWaypoint());
    }

    private bool HasFinishedPath()
    {
        return nextIndex >= path.Count;
    }

    private void Arrive()
    {
        arrived = true;
        ReachedGoal?.Invoke();
    }
}
