using System;
using UnityEngine;

public class FlyerMover : MonoBehaviour, IEnemyMover
{
    [SerializeField] private float speed = 1.5f;

    private Vector3 start;
    private Vector3 goal;
    private float length;
    private bool moving;

    public float SpeedMultiplier { get; set; } = 1f;
    public float Traveled { get; private set; }
    public float Progress => length > 0f ? Mathf.Min(1f, Traveled / length) : 1f;

    public event Action ReachedGoal;

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void Begin(Waypoints path)
    {
        start = path.Get(0);
        goal = path.Get(path.Count - 1);
        length = Vector3.Distance(start, goal);
        Traveled = 0f;
        transform.position = start;
        moving = true;
    }

    private void Update()
    {
        if (!moving) return;

        Traveled += speed * SpeedMultiplier * Time.deltaTime;
        transform.position = Vector3.Lerp(start, goal, Progress);

        if (Progress < 1f) return;

        moving = false;
        ReachedGoal?.Invoke();
    }
}
