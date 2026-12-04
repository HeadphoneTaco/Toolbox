namespace Toolbox.Tools.Editor
{
    /// <summary>Builds the Console and Scene view text shown after copying or pasting lighting settings.</summary>
    public static class LightingMessages
    {
        /// <summary>Name shown for a scene that has not been saved yet.</summary>
        public const string UnsavedName = "Untitled";

        /// <summary>Text for a finished copy.</summary>
        public static string Copied(string sceneName)
        {
            return $"Copied lighting settings from {Display(sceneName)}";
        }

        /// <summary>Text for a finished paste.</summary>
        public static string Pasted(string sourceSceneName, string targetSceneName)
        {
            return $"Pasted lighting settings from {Display(sourceSceneName)} into {Display(targetSceneName)}";
        }

        private static string Display(string sceneName)
        {
            return string.IsNullOrEmpty(sceneName) ? UnsavedName : sceneName;
        }
    }
}
