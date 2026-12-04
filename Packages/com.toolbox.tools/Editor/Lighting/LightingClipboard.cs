namespace Toolbox.Tools.Editor
{
    /// <summary>Holds the last copied lighting snapshot and pastes it on request.</summary>
    public static class LightingClipboard
    {
        private static LightingSnapshot _snapshot;
        private static string _sourceSceneName = string.Empty;

        /// <summary>Name of the scene the current copy came from (empty for an unsaved scene).</summary>
        public static string SourceSceneName => _sourceSceneName;

        /// <summary>Name of the active scene (empty for an unsaved scene).</summary>
        public static string ActiveSceneName => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        /// <summary>True once something has been copied.</summary>
        public static bool HasCopy => _snapshot != null;

        /// <summary>Copies the active scene's lighting settings.</summary>
        public static void Copy()
        {
            _snapshot = LightingSnapshot.Capture();
            _sourceSceneName = ActiveSceneName;
        }

        /// <summary>Pastes into the active scene. Returns false, changing nothing, if nothing was copied.</summary>
        public static bool Paste()
        {
            if (_snapshot == null)
            {
                return false;
            }

            _snapshot.Apply();
            return true;
        }

        /// <summary>Forgets the copy.</summary>
        public static void Clear()
        {
            _snapshot = null;
            _sourceSceneName = string.Empty;
        }
    }
}
