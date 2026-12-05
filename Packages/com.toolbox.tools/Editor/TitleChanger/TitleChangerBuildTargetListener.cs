#nullable enable
using UnityEditor;
using UnityEditor.Build;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>
    /// Refreshes the editor title when the active build target changes.
    /// Unity finds this class by its interface and creates it itself, so it needs no subscription or clean-up.
    /// </summary>
    internal sealed class TitleChangerBuildTargetListener : IActiveBuildTargetChanged
    {
        public int callbackOrder => 0;

        public void OnActiveBuildTargetChanged(BuildTarget previousTarget, BuildTarget newTarget)
        {
            UnityEditorTitleChanger.Refresh();
        }
    }
}
