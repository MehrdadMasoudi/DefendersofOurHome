using System;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    [SerializeField] private float speed = 1f;

    private Waypoints path;
    private int nextIndex;
    private bool arrived;

    public float SpeedMultiplier { get; set; } = 1f;
    public float Traveled { get; private set; }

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
    }

    private void Update()
    {
        if (!IsMoving) return;

        Move(speed * SpeedMultiplier * Time.deltaTime);

        if (HasFinishedPath()) Arrive();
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
