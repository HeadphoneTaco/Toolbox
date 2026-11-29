#nullable enable
using System.IO;
using UnityEditor;
using UnityEditor.VersionControl;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>Makes an asset file writable before it is resaved. Lets tests replace version control.</summary>
    public interface IResaveFileOps
    {
        /// <summary>Returns true when the asset file can now be written.</summary>
        bool MakeEditable(string assetPath);
    }

    /// <summary>
    /// With a version control provider active (Perforce, Plastic...) the file is checked out through Unity's own API.
    /// With none (plain git) a read-only file stays read-only and is reported as not editable.
    /// </summary>
    public sealed class UnityResaveFileOps : IResaveFileOps
    {
        public bool MakeEditable(string assetPath)
        {
            if (Provider.isActive)
            {
                return AssetDatabase.MakeEditable(assetPath);
            }

            FileInfo file = new FileInfo(assetPath);
            return !file.Exists || !file.IsReadOnly;
        }
    }
}
