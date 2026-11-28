using Toolbox.Core;
using UnityEngine;

/// <summary>Shows [ReadOnly] and [ToggleButton] in the default (UI Toolkit) Inspector, for the manual check in PR #50.</summary>
public class InspectorAttributesCheck : MonoBehaviour
{
    [ReadOnly] public int Locked = 3;

    [ToggleButton] public bool Switch;

    [ToggleButton] public int Wrong;
}
