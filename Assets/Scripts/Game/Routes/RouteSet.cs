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

    public Route Pick(string routeId, System.Random random)
    {
        Route specific = Find(routeId);
        if (specific != null && specific.IsOpen) return specific;

        return Pick(random);
    }

    public bool IsOpen(string routeId)
    {
        if (string.IsNullOrEmpty(routeId)) return AnyOpen();

        Route route = Find(routeId);
        return route != null && route.IsOpen;
    }

    public void SetActive(string routeId, bool active)
    {
        Route route = Find(routeId);

        if (route == null)
        {
            Debug.LogWarning("No route with id '" + routeId + "'.");
            return;
        }

        route.SetActive(active);
    }

    private bool AnyOpen()
    {
        foreach (Route route in routes)
        {
            if (route.IsOpen) return true;
        }

        return false;
    }

    private Route Find(string routeId)
    {
        if (string.IsNullOrEmpty(routeId)) return null;

        foreach (Route route in routes)
        {
            if (string.Equals(route.Id, routeId, System.StringComparison.OrdinalIgnoreCase)) return route;
        }

        return null;
    }
}
