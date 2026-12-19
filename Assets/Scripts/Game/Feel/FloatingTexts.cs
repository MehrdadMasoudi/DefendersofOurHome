using System.Collections.Generic;
using UnityEngine;

public class FloatingTexts : MonoBehaviour
{
    private struct Entry
    {
        public Vector3 Position;
        public string Text;
        public Color Color;
        public float Age;
    }

    [SerializeField] private Camera worldCamera;
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float riseSpeed = 0.8f;
    [SerializeField] private int maxEntries = 80;
    [SerializeField] private Color damageColor = new Color(1f, 0.9f, 0.3f);
    [SerializeField] private Color goldColor = new Color(0.5f, 1f, 0.5f);

    private readonly List<Entry> entries = new List<Entry>();
    private GUIStyle style;

    private void OnEnable()
    {
        Enemy.Damaged += OnDamage;
        FeelEvents.GoldGained += OnGold;
    }

    private void OnDisable()
    {
        Enemy.Damaged -= OnDamage;
        FeelEvents.GoldGained -= OnGold;
    }

    private void Start()
    {
        if (worldCamera == null) worldCamera = Camera.main;
    }

    private void Update()
    {
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            Entry entry = entries[i];
            entry.Age += Time.deltaTime;

            if (entry.Age >= lifetime) entries.RemoveAt(i);
            else entries[i] = entry;
        }
    }

    private void OnDamage(Vector3 position, float amount)
    {
        if (amount <= 0f) return;
        Add(position, Mathf.Max(1, Mathf.RoundToInt(amount)).ToString(), damageColor);
    }

    private void OnGold(Vector3 position, int amount)
    {
        Add(position + new Vector3(0.3f, 0.2f, 0f), "+" + amount, goldColor);
    }

    private void Add(Vector3 position, string text, Color color)
    {
        if (entries.Count >= maxEntries) entries.RemoveAt(0);
        entries.Add(new Entry { Position = position, Text = text, Color = color, Age = 0f });
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;

        CreateStyle();

        foreach (Entry entry in entries)
        {
            Vector3 world = entry.Position + Vector3.up * (entry.Age * riseSpeed);
            Vector3 screen = worldCamera.WorldToScreenPoint(world);
            if (screen.z < 0f) continue;

            style.normal.textColor = new Color(entry.Color.r, entry.Color.g, entry.Color.b, 1f - entry.Age / lifetime);
            GUI.Label(new Rect(screen.x - 40f, Screen.height - screen.y - 20f, 80f, 40f), entry.Text, style);
        }
    }

    private void CreateStyle()
    {
        if (style != null) return;

        style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22,
            fontStyle = FontStyle.Bold
        };
    }
}
