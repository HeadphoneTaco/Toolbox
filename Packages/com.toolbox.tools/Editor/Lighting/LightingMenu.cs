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
            Report(LightingMessages.Copied(LightingClipboard.SourceSceneName));
        }

        [MenuItem(PastePath)]
        private static void Paste()
        {
            try
            {
                if (LightingClipboard.Paste())
                {
                    Report(LightingMessages.Pasted(LightingClipboard.SourceSceneName, LightingClipboard.ActiveSceneName));
                }
            }
            catch (InvalidOperationException e)
            {
                Debug.LogError(e.Message);
            }
        }

        private static void Report(string message)
        {
            Debug.Log(message);
            SceneView.lastActiveSceneView?.ShowNotification(new GUIContent(message));
        }

        [MenuItem(PastePath, true)]
        private static bool PasteValidate()
        {
            return LightingClipboard.HasCopy;
        }
    }
}
