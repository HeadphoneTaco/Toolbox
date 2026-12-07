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
        // How often the Windows title is checked, in case Unity rewrites it
        // without calling the title hook. Reading a window title is cheap.
        private const double WindowsTitleCheckSeconds = 1.0;

        // Our title (without Unity's prefix and tag) while the override is on and Windows can rewrite the window; null otherwise.
        private static string? _windowsTitle;
        // The prefix and tag Unity last wrote around our title, read from the real window text; null until seen.
        private static string? _unityPrefix;
        private static string? _unityTag;
        // The last text this class wrote through Windows, so it is not mistaken for Unity's own text.
        private static string? _lastWritten;
        private static double _nextWindowsTitleCheck;
        private static bool _isForcingRewrite;

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.updateMainWindowTitle -= OnUpdateTitle;
            EditorApplication.updateMainWindowTitle += OnUpdateTitle;
            // Unity may not rebuild the title itself on every scene change, so ask for it. TitleChangerBuildTargetListener does the same for build target changes.
            EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            EditorApplication.update -= CheckWindowsTitle;
            EditorApplication.update += CheckWindowsTitle;
            AssemblyReloadEvents.beforeAssemblyReload -= Unsubscribe;
            AssemblyReloadEvents.beforeAssemblyReload += Unsubscribe;
            EditorApplication.UpdateMainWindowTitle();
        }

        private static void Unsubscribe()
        {
            EditorApplication.updateMainWindowTitle -= OnUpdateTitle;
            EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorApplication.update -= CheckWindowsTitle;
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
                _windowsTitle = null;
                MarkForcedRewrite(descriptor);
                return; // Leave Unity's own title untouched.
            }

            string root = TitleText.ProjectRootFromDataPath(Application.dataPath);
            string info = settings.IncludeVersionControlInfo ? GetVersionControlInfo(root) : string.Empty;
            string title = TitleText.Build(TitleText.ProjectFolderName(root), Application.unityVersion, settings.IncludeVersionControlInfo, info,
                settings.IncludeSceneName, descriptor.activeSceneName, settings.IncludeBuildTarget, descriptor.targetName,
                settings.IncludeProjectName, settings.IncludeUnityVersion);
            descriptor.title = title; // Empty when every part is off, which leaves the title bar blank.
            MarkForcedRewrite(descriptor);

            // Unity adds its administrator prefix and graphics API tag after this hook returns, so dropping either
            // means rewriting the window title through Windows once Unity has finished.
            _windowsTitle = WindowsTitleBar.IsSupported ? title : null;
            if (_windowsTitle != null)
            {
                EditorApplication.delayCall -= ApplyWindowsTitle;
                EditorApplication.delayCall += ApplyWindowsTitle;
            }
        }

        private static void ApplyWindowsTitle()
        {
            if (_windowsTitle == null)
            {
                return;
            }

            string? current = WindowsTitleBar.Read();
            if (current == null)
            {
                return;
            }

            // Learn Unity's prefix and tag from text Unity wrote, not from text we wrote ourselves.
            if (current != _lastWritten && WindowTitleParts.TrySplit(current, _windowsTitle, out string prefix, out string tag))
            {
                _unityPrefix = prefix;
                _unityTag = tag;
            }

            if (_unityPrefix == null || _unityTag == null)
            {
                return;
            }

            TitleChangerSettings settings = TitleChangerSettings.instance;
            string wanted = WindowTitleParts.Assemble(_unityPrefix, _windowsTitle, _unityTag, settings.IncludeAdministrator, settings.IncludeGraphicsApi);
            if (wanted != current && WindowsTitleBar.SetIfDifferent(wanted))
            {
                _lastWritten = wanted;
            }
        }

        private static void CheckWindowsTitle()
        {
            if (_windowsTitle == null || EditorApplication.timeSinceStartup < _nextWindowsTitleCheck)
            {
                return;
            }

            _nextWindowsTitleCheck = EditorApplication.timeSinceStartup + WindowsTitleCheckSeconds;
            ApplyWindowsTitle();
        }

        // A throwaway trailing space, so the first of ForceRefresh's two passes differs from the second.
        private static void MarkForcedRewrite(ApplicationTitleDescriptor descriptor)
        {
            if (_isForcingRewrite)
            {
                descriptor.title += " ";
            }
        }

        /// <summary>
        /// Re-applies the title after a setting changed, making Unity write the window title again even when its
        /// own title text is unchanged. Unity skips the window when its text is the same, and then a graphics API tag
        /// hidden through Windows would not come back (measured in the 6000.3.15f1 editor).
        /// </summary>
        public static void ForceRefresh()
        {
            _isForcingRewrite = true;
            try
            {
                EditorApplication.UpdateMainWindowTitle();
            }
            finally
            {
                _isForcingRewrite = false;
            }

            EditorApplication.UpdateMainWindowTitle();
        }

        /// <summary>Re-applies the title after something Unity shows in it changed.</summary>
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
