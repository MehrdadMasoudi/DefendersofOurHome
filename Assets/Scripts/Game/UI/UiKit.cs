using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class UiKit
{
    public static readonly Color Scrim = new Color(0.04f, 0.03f, 0.06f, 0.78f);
    public static readonly Color Panel = new Color(0.11f, 0.10f, 0.14f, 0.97f);
    public static readonly Color Border = new Color(0.30f, 0.27f, 0.38f, 1f);
    public static readonly Color Accent = new Color(0.95f, 0.78f, 0.38f, 1f);
    public static readonly Color Text = new Color(0.93f, 0.91f, 0.96f, 1f);
    public static readonly Color Muted = new Color(0.60f, 0.58f, 0.66f, 1f);
    public static readonly Color Bad = new Color(0.90f, 0.45f, 0.45f, 1f);

    public static CanvasGroup Canvas(string name, Transform parent, int order)
    {
        GameObject root = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        root.transform.SetParent(parent, false);

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        return root.GetComponent<CanvasGroup>();
    }

    public static Image Fill(Transform parent, Color color)
    {
        Image image = Box(parent, color, Vector2.zero, Vector2.zero);
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        return image;
    }

    public static Image Box(Transform parent, Color color, Vector2 position, Vector2 size)
    {
        Image image = new GameObject("Box", typeof(Image)).GetComponent<Image>();
        image.color = color;
        Place(image.rectTransform, parent, position, size);
        return image;
    }

    public static Image Frame(Transform parent, Vector2 position, Vector2 size)
    {
        Image image = Box(parent, Panel, position, size);
        Outline outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = Border;
        outline.effectDistance = new Vector2(4f, -4f);
        return image;
    }

    public static TMP_Text Label(Transform parent, string text, float fontSize, Color color, Vector2 position, Vector2 size)
    {
        TextMeshProUGUI label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        Place(label.rectTransform, parent, position, size);
        return label;
    }

    public static Button Button(Image image, UnityAction onClick)
    {
        Button button = image.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);
        return button;
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
