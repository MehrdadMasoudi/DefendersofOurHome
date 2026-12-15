using UnityEngine;

public class RouteSet : MonoBehaviour
{
    private Route[] routes;
    private float[] weights;
    private bool[] open;

    private void Awake()
    {
        routes = GetComponentsInChildren<Route>(true);
        weights = new float[routes.Length];
        open = new bool[routes.Length];
    }

    public Route Pick(System.Random random)
    {
        for (int i = 0; i < routes.Length; i++)
        {
            weights[i] = routes[i].Weight;
            open[i] = routes[i].IsOpen;
        }

        int index = RouteChooser.Pick(weights, open, random);
        return index < 0 ? null : routes[index];
    }
}
