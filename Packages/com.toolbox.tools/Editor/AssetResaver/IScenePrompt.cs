#nullable enable
using UnityEditor.SceneManagement;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>
    /// Asks what to do with unsaved changes in the open scenes before scene files are resaved. A seam so tests can answer
    /// without Unity's dialog.
    /// </summary>
    public interface IScenePrompt
    {
        /// <summary>
        /// Returns true when the open scenes are all saved (or none had changes) and the run may go on, false when the
        /// user cancelled.
        /// </summary>
        bool SaveModifiedScenes();
    }

    /// <summary>Unity's own save prompt: it only appears when an open scene has unsaved changes.</summary>
    public sealed class UnityScenePrompt : IScenePrompt
    {
        public bool SaveModifiedScenes()
        {
            return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }
    }
}
