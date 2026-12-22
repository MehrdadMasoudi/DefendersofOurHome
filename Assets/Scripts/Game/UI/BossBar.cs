using UnityEngine;

public class BossBar : MonoBehaviour
{
    [SerializeField] private float width = 640f;
    [SerializeField] private Color fillColor = new Color(0.85f, 0.25f, 0.3f);
    [SerializeField] private Color backColor = new Color(0f, 0f, 0f, 0.6f);

    private GUIStyle style;
    private Enemy boss;

    private void Update()
    {
        if (boss != null) return;

        boss = FindBoss();
    }

    private static Enemy FindBoss()
    {
        var enemies = EnemyRegistry.Active;

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].Kind == EnemyKind.Boss) return enemies[i];
        }

        return null;
    }

    private void OnGUI()
    {
        if (boss == null || Event.current.type != EventType.Repaint) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22, fontStyle = FontStyle.Bold };
        }

        Rect back = new Rect((Screen.width - width) / 2f, 70f, width, 34f);
        Rect fill = new Rect(back.x + 3f, back.y + 3f, (width - 6f) * boss.HealthFraction, 28f);

        GUI.color = backColor;
        GUI.DrawTexture(back, Texture2D.whiteTexture);

        GUI.color = fillColor;
        GUI.DrawTexture(fill, Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(back, boss.DisplayName, style);
    }
}
