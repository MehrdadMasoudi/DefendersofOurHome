using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RadialItem
{
    public string Label;
    public string Tooltip;
    public string Badge;
    public Sprite Icon;
    public bool Enabled = true;
    public Color Tint = Color.white;
    public Action OnClick;
    public Key Hotkey = Key.None;
    public string HotkeyLabel;
    public int Cost;
    public float PreviewRange;
    public bool NeedsConfirm;
}
