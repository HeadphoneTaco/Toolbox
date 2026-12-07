#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>Per-machine title changer switches, kept in the user preferences folder (CoreUtils used EditorPrefs).</summary>
    [FilePath("Toolbox/ToolboxTitleChanger.asset", FilePathAttribute.Location.PreferencesFolder)]
    public class TitleChangerSettings : ScriptableSingleton<TitleChangerSettings>
    {
        [SerializeField] private bool _overrideWindowName;
        [SerializeField] private bool _includeVersionControlInfo;
        [SerializeField] private bool _includeSceneName;
        [SerializeField] private bool _includeBuildTarget;
        // On by default, so a saved file from before these switches existed keeps the title it had.
        [SerializeField] private bool _includeProjectName = true;
        [SerializeField] private bool _includeUnityVersion = true;
        [SerializeField] private bool _includeGraphicsApi = true;
        [SerializeField] private bool _includeAdministrator = true;

        /// <summary>Off removes the prefix Unity adds when it runs as administrator (such as "Administrator: "). Windows only; see WindowsTitleBar.</summary>
        public bool IncludeAdministrator
        {
            get => _includeAdministrator;
            set => _includeAdministrator = value;
        }

        /// <summary>Off hides Unity's graphics API tag (such as "&lt;DX12&gt;"). Windows only; see WindowsTitleBar.</summary>
        public bool IncludeGraphicsApi
        {
            get => _includeGraphicsApi;
            set => _includeGraphicsApi = value;
        }

        public bool IncludeProjectName
        {
            get => _includeProjectName;
            set => _includeProjectName = value;
        }

        public bool IncludeUnityVersion
        {
            get => _includeUnityVersion;
            set => _includeUnityVersion = value;
        }

        public bool OverrideWindowName
        {
            get => _overrideWindowName;
            set => _overrideWindowName = value;
        }

        public bool IncludeVersionControlInfo
        {
            get => _includeVersionControlInfo;
            set => _includeVersionControlInfo = value;
        }

        public bool IncludeSceneName
        {
            get => _includeSceneName;
            set => _includeSceneName = value;
        }

        public bool IncludeBuildTarget
        {
            get => _includeBuildTarget;
            set => _includeBuildTarget = value;
        }

        public void SaveSettings()
        {
            Save(true);
        }
    }
}
