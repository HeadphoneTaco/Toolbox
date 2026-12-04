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
