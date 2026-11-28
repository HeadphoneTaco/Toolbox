using System.Collections.Generic;
using Toolbox.Core;
using UnityEngine;

/// <summary>Drawn by an IMGUI custom editor, to check the [ReadOnly] fallback and ReorderableListGUI for PR #50.</summary>
public class InspectorListCheck : MonoBehaviour
{
    [ReadOnly] public int LockedInImgui = 7;

    public List<ManualCheckItem> Items = new List<ManualCheckItem>();
}
