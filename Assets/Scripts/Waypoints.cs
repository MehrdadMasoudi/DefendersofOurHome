using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public int Count => transform.childCount;

    public Vector3 Get(int index)
    {
        return transform.GetChild(index).position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < Count; i++)
        {
            Gizmos.DrawSphere(Get(i), 0.15f);
            if (i > 0) Gizmos.DrawLine(Get(i - 1), Get(i));
        }
    }
}
