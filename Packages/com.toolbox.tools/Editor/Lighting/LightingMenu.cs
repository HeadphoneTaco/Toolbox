using System;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    internal static class LightingMenu
    {
        private const string CopyPath = "Tools/Toolbox/Copy Lighting Settings";
        private const string PastePath = "Tools/Toolbox/Paste Lighting Settings";

        [MenuItem(CopyPath)]
        private static void Copy()
        {
            LightingClipboard.Copy();
        }

        [MenuItem(PastePath)]
        private static void Paste()
        {
            try
            {
                LightingClipboard.Paste();
            }
            catch (InvalidOperationException e)
            {
                Debug.LogError(e.Message);
            }
        }

        [MenuItem(PastePath, true)]
        private static bool PasteValidate()
        {
            return LightingClipboard.HasCopy;
        }
    }
}
