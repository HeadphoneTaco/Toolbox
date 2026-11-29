#nullable enable
namespace Toolbox.Core.Editor
{
    /// <summary>Static entry point other editor code uses to read and change Toolbox settings.</summary>
    public static class ToolboxSettings
    {
        /// <summary>User scope. When true, asset imports are logged. Default false.</summary>
        public static bool LogAssetImports
        {
            get => ToolboxUserSettings.instance.LogAssetImports;
            set
            {
                if (ToolboxUserSettings.instance.LogAssetImports == value)
                {
                    return;
                }

                ToolboxUserSettings.instance.LogAssetImports = value;
                ToolboxUserSettings.instance.SaveSettings();
            }
        }

        /// <summary>User scope. When true, the asset bucket watcher does nothing, so no bucket updates itself. Default false.</summary>
        public static bool DisableAssetBucketScanning
        {
            get => ToolboxUserSettings.instance.DisableAssetBucketScanning;
            set
            {
                if (ToolboxUserSettings.instance.DisableAssetBucketScanning == value)
                {
                    return;
                }

                ToolboxUserSettings.instance.DisableAssetBucketScanning = value;
                ToolboxUserSettings.instance.SaveSettings();
            }
        }
    }
}
