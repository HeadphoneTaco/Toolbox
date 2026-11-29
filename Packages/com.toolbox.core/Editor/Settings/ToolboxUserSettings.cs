#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Settings for this machine only. Stored in the per-user preferences folder, not version controlled.</summary>
    [FilePath("Toolbox/ToolboxUserSettings.asset", FilePathAttribute.Location.PreferencesFolder)]
    public class ToolboxUserSettings : ScriptableSingleton<ToolboxUserSettings>
    {
        [SerializeField] private bool _logAssetImports;

        [SerializeField] private bool _disableAssetBucketScanning;

        public bool LogAssetImports
        {
            get => _logAssetImports;
            set => _logAssetImports = value;
        }

        public bool DisableAssetBucketScanning
        {
            get => _disableAssetBucketScanning;
            set => _disableAssetBucketScanning = value;
        }

        public void SaveSettings()
        {
            Save(true);
        }
    }
}
