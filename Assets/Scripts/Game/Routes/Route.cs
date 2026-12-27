using UnityEngine;

public class Route : MonoBehaviour
{
    [SerializeField] private string id;
    [SerializeField] private Waypoints path;
    [SerializeField] private float weight = 1f;
    [SerializeField] private bool startsActive = true;
    [SerializeField] private GameObject roadVisual;

    private bool active;
    private float blockedUntil;

    public string Id => id;
    public Waypoints Path => path;
    public float Weight => weight;
    public bool IsActive => active;
    public bool IsOpen => active && Time.time >= blockedUntil;

    private void Awake()
    {
        SetActive(startsActive);
    }

    public void SetActive(bool value)
    {
        active = value;
        if (roadVisual != null) roadVisual.SetActive(value);
    }

    public void BlockFor(float seconds)
    {
        blockedUntil = Time.time + seconds;
    }
}
