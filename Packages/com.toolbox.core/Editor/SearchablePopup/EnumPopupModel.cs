#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Maps an enum property's display names and value index to pop-up labels and button text.</summary>
    internal static class EnumPopupModel
    {
        public static bool IsValidIndex(IReadOnlyList<string> names, int index)
        {
            return index >= 0 && index < names.Count;
        }

        /// <summary>Text for the closed button: the chosen name, or empty when the index is out of range.</summary>
        public static string ButtonText(IReadOnlyList<string> names, int index)
        {
            return IsValidIndex(names, index) ? names[index] : string.Empty;
        }

        public static GUIContent[] Labels(IReadOnlyList<string> names)
        {
            GUIContent[] labels = new GUIContent[names.Count];
            for (int i = 0; i < names.Count; i++)
            {
                labels[i] = new GUIContent(names[i]);
            }

            return labels;
        }
    }
}
