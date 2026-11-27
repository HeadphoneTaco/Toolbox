#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Settings shared by everyone on the project. Stored in ProjectSettings/ (version controlled).</summary>
    [FilePath("ProjectSettings/ToolboxProjectSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    public class ToolboxProjectSettings : ScriptableSingleton<ToolboxProjectSettings>
    {
        [SerializeField] private int _schemaVersion = 1;

        public int SchemaVersion
        {
            get => _schemaVersion;
            set => _schemaVersion = value;
        }

        public void SaveSettings()
        {
            Save(true);
        }
    }
}
