using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Shows a searchable drop-down of compatible assets based on the provided filters and assigns
    /// the first one (or DefaultName) when the field is empty.
    /// </summary>
    public class AutoFillAssetAttribute : PropertyAttribute
    {
        /// <summary>If true the asset can be unassigned and is not assigned by default.</summary>
        public bool CanBeNull;

        /// <summary>Optional name of the asset to assign by default, if found.</summary>
        public string DefaultName = "";

        /// <summary>Extra AssetDatabase filter. The type ('t:') is auto-added unless given here.</summary>
        public string SearchFilter = "";

        /// <summary>Folder path to restrict the asset search to.</summary>
        public string SearchFolder = "";
    }
}
