using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RadialMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private RectTransform disc;
    [SerializeField] private Image background;
    [SerializeField] private Image ring;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_Text badge;
    [SerializeField] private GameObject hotkeyRoot;
    [SerializeField] private TMP_Text hotkey;

    public Button Button => button;
    public RectTransform Rect => (RectTransform)transform;
    public bool Hovered { get; private set; }

    public void OnPointerEnter(PointerEventData eventData) => Hovered = true;

    public void OnPointerExit(PointerEventData eventData) => Hovered = false;

    private void OnDisable() => Hovered = false;

    public void Show(RadialItem item, Color backColor, Color ringColor, Color badgeColor, bool highlighted, string badgeText)
    {
        background.color = backColor;
        ring.enabled = highlighted;
        ring.color = ringColor;
        disc.localScale = Vector3.one * (highlighted ? 1.12f : 1f);

        Color tint = item.Tint;
        tint.a *= item.Enabled ? 1f : 0.4f;

        bool hasIcon = item.Icon != null;
        icon.enabled = hasIcon;
        icon.sprite = item.Icon;
        icon.color = tint;
        label.enabled = !hasIcon;
        label.text = item.Label;
        label.color = tint;

        badge.text = badgeText;
        badge.color = badgeColor;

        hotkeyRoot.SetActive(!string.IsNullOrEmpty(item.HotkeyLabel) && !PointerInput.IsTouch);
        hotkey.text = item.HotkeyLabel;
    }
}
