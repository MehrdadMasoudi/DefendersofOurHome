using UnityEngine;

public class PathTester : MonoBehaviour
{
    [SerializeField] private Waypoints path;
    [SerializeField] private PathFollower follower;

    private void Start()
    {
        follower.ReachedGoal += () => Debug.Log("Reached goal");
        follower.Begin(path);
    }
}
