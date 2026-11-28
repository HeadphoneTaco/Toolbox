#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>Works on project assets under Assets/. Moves keep GUIDs because they go through the AssetDatabase.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Asset Dragnet/Unity Dragnet Config", fileName = "UnityDragnetConfig")]
    public class UnityDragnetConfig : BaseDragnetConfig
    {
        public string AssetFilter = "t:Prefab";

        public override string RootPath => "Assets";

        protected override List<string> ReadPaths(out string? error)
        {
            error = null;
            IEnumerable<string> allAssetPaths = string.IsNullOrEmpty(AssetFilter)
                ? AssetDatabase.GetAllAssetPaths()
                : AssetDatabase.FindAssets(AssetFilter).Select(AssetDatabase.GUIDToAssetPath);

            // File.Exists leaves out folders; TrimRoot leaves out other roots such as "Assets2/".
            return DragnetEngine.TrimRoot(allAssetPaths.Where(File.Exists), RootPath);
        }

        protected override IDragnetFileOps CreateFileOps()
        {
            return new AssetDatabaseDragnetFileOps();
        }

        protected override void PostMove()
        {
            AssetDatabase.Refresh();
        }
    }
}
