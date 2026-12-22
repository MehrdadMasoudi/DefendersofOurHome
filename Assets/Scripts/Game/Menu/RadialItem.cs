using System;
using UnityEngine;

public class RadialItem
{
    public string Label;
    public string Tooltip;
    public string Badge;
    public Sprite Icon;
    public bool Enabled = true;
    public Color Tint = Color.white;
    public Action OnClick;
}
