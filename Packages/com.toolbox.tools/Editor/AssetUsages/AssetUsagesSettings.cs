#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// The Asset Usages switches. Shared with the project (ProjectSettings/), as CoreUtils kept them, and shown in the
    /// Shared section of the Project Settings "Toolbox" page.
    /// </summary>
    [FilePath("ProjectSettings/ToolboxAssetUsages.asset", FilePathAttribute.Location.ProjectFolder)]
    public class AssetUsagesSettings : ScriptableSingleton<AssetUsagesSettings>
    {
        [SerializeField] private bool _disableGuidDatabase;
        [SerializeField] private bool _disableWeeklyScans;

        /// <summary>When true the database is not opened, not updated on import and the windows say so.</summary>
        public bool DisableGuidDatabase
        {
            get => _disableGuidDatabase;
            set => _disableGuidDatabase = value;
        }

        /// <summary>When true the database is not rebuilt every seven days.</summary>
        public bool DisableWeeklyScans
        {
            get => _disableWeeklyScans;
            set => _disableWeeklyScans = value;
        }

        public void SaveSettings()
        {
            Save(true);
        }
    }
}
