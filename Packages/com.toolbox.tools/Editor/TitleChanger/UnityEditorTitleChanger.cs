#nullable enable
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.VersionControl;
using UnityEngine;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>
    /// Puts the project folder, the scene name, the build target, the Unity version and optionally version control info in the editor's main window title.
    /// Uses Unity's own title hook, so it works on every platform and survives Unity rewriting the title.
    /// </summary>
    internal static class UnityEditorTitleChanger
    {
        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.updateMainWindowTitle -= OnUpdateTitle;
            EditorApplication.updateMainWindowTitle += OnUpdateTitle;
            // Unity may not rebuild the title itself on every scene or target change, so ask for it.
            EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            EditorUserBuildSettings.activeBuildTargetChanged -= Refresh;
            EditorUserBuildSettings.activeBuildTargetChanged += Refresh;
            AssemblyReloadEvents.beforeAssemblyReload -= Unsubscribe;
            AssemblyReloadEvents.beforeAssemblyReload += Unsubscribe;
            EditorApplication.UpdateMainWindowTitle();
        }

        private static void Unsubscribe()
        {
            EditorApplication.updateMainWindowTitle -= OnUpdateTitle;
            EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorUserBuildSettings.activeBuildTargetChanged -= Refresh;
            AssemblyReloadEvents.beforeAssemblyReload -= Unsubscribe;
        }

        private static void OnSceneChanged(UnityEngine.SceneManagement.Scene previous, UnityEngine.SceneManagement.Scene current)
        {
            Refresh();
        }

        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
        {
            Refresh();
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
            descriptor.title = TitleText.Build(TitleText.ProjectFolderName(root), Application.unityVersion, settings.IncludeVersionControlInfo, info,
                settings.IncludeSceneName, descriptor.activeSceneName, settings.IncludeBuildTarget, descriptor.targetName);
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
