using System;
using Toolbox.Core;
using UnityEngine;

public enum PopupCheckColour
{
    Red,
    Green,
    Blue,
}

[Flags]
public enum PopupCheckFlags
{
    None = 0,
    One = 1,
    Two = 2,
    Four = 4,
}

/// <summary>Manual check component for PR #18: two enum fields drawn with the searchable pop-up.</summary>
public class PopupEnumCheck : MonoBehaviour
{
    [SearchableEnum]
    public PopupCheckColour Colour = PopupCheckColour.Red;

    [SearchableEnum]
    public PopupCheckFlags Flags = PopupCheckFlags.One;
}
