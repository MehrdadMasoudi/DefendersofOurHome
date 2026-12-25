using UnityEngine;

public static class MenuGraphics
{
    private const int Size = 128;

    private static Texture2D circle;
    private static Texture2D ring;
    private static Texture2D thinRing;

    public static Texture2D Circle
    {
        get
        {
            if (circle == null) circle = Create(0f);
            return circle;
        }
    }

    public static Texture2D Ring
    {
        get
        {
            if (ring == null) ring = Create(0.86f);
            return ring;
        }
    }

    public static Texture2D ThinRing
    {
        get
        {
            if (thinRing == null) thinRing = Create(0.97f);
            return thinRing;
        }
    }

    public static void DrawSprite(Rect rect, Sprite sprite)
    {
        if (sprite == null) return;

        Texture2D texture = sprite.texture;
        Rect source = sprite.textureRect;
        Rect uv = new Rect(source.x / texture.width, source.y / texture.height, source.width / texture.width, source.height / texture.height);

        float aspect = source.width / source.height;
        Rect fitted = rect;

        if (aspect > 1f)
        {
            fitted.height = rect.width / aspect;
            fitted.y += (rect.height - fitted.height) / 2f;
        }
        else
        {
            fitted.width = rect.height * aspect;
            fitted.x += (rect.width - fitted.width) / 2f;
        }

        GUI.DrawTextureWithTexCoords(fitted, texture, uv);
    }

    private static Texture2D Create(float innerRadius)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp
        };

        float center = (Size - 1) / 2f;

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float distance = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center)) / center;
                float outer = Mathf.Clamp01((1f - distance) * center / 1.5f);
                float inner = innerRadius > 0f ? Mathf.Clamp01((distance - innerRadius) * center / 1.5f) : 1f;

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Min(outer, inner)));
            }
        }

        texture.Apply();
        return texture;
    }
}
