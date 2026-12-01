#nullable enable
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>
    /// Puts the project folder, the Unity version and optionally version control info in the editor's main window title.
    /// Uses Unity's own title hook, so it works on every platform and survives Unity rewriting the title.
    /// </summary>
    internal static class UnityEditorTitleChanger
    {
        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.updateMainWindowTitle -= OnUpdateTitle;
            EditorApplication.updateMainWindowTitle += OnUpdateTitle;
            EditorApplication.UpdateMainWindowTitle();
        }

        private static void OnUpdateTitle(ApplicationTitleDescriptor descriptor)
        {
            TitleChangerSettings settings = TitleChangerSettings.instance;
            if (!settings.OverrideWindowName)
            {
                return; // Leave Unity's own title untouched.
            }

            string root = TitleText.ProjectRootFromDataPath(Application.dataPath);
            string info = settings.IncludeVersionControlInfo ? GetVersionControlInfo(root) : string.Empty;
            descriptor.title = TitleText.Build(TitleText.ProjectFolderName(root), Application.unityVersion, settings.IncludeVersionControlInfo, info);
        }

        /// <summary>Re-applies the title after a setting changed.</summary>
        public static void Refresh()
        {
            EditorApplication.UpdateMainWindowTitle();
        }

        private static string GetVersionControlInfo(string projectRoot)
        {
            Plugin? activePlugin = Provider.GetActivePlugin();
            if (activePlugin == null)
            {
                string? branch = GitBranchReader.Read(projectRoot);
                return branch ?? TitleText.NoVersionControl;
            }

            // Perforce shows its workspace.
            foreach (ConfigField field in activePlugin.configFields)
            {
                if (field.name.IndexOf("workspace", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return EditorUserSettings.GetConfigValue(field.name);
                }
            }

            return activePlugin.name;
        }
    }
}
