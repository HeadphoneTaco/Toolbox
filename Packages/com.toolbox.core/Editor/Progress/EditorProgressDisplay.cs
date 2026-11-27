#nullable enable
using UnityEditor;

namespace Toolbox.Core.Editor
{
    /// <summary>The real pop-up progress bar (EditorUtility).</summary>
    internal sealed class EditorProgressDisplay : IProgressDisplay
    {
        public static readonly EditorProgressDisplay Instance = new EditorProgressDisplay();

        public double Now => EditorApplication.timeSinceStartup;

        public bool Show(string title, string info, float progress, bool cancelable)
        {
            if (cancelable)
            {
                return EditorUtility.DisplayCancelableProgressBar(title, info, progress);
            }

            EditorUtility.DisplayProgressBar(title, info, progress);
            return false;
        }

        public void Clear()
        {
            EditorUtility.ClearProgressBar();
        }
    }
}
