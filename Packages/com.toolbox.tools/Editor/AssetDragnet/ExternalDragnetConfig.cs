#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>Works on plain files in any folder on disk. Files move with System.IO and nothing is imported.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Asset Dragnet/External Dragnet Config", fileName = "ExternalDragnetConfig")]
    public class ExternalDragnetConfig : BaseDragnetConfig
    {
        [FormerlySerializedAs("m_RootFolder")]
        [SerializeField] private string _rootFolder = "";

        public override string RootPath => DragnetEngine.NormalizeRoot(_rootFolder);

        public string RootFolder
        {
            get => _rootFolder;
            set => _rootFolder = DragnetEngine.NormalizeRoot(value);
        }

        protected override List<string> ReadPaths(out string? error)
        {
            error = null;
            string root = RootPath;
            if (root.Length == 0)
            {
                error = "No root folder chosen.";
                return new List<string>();
            }

            if (!Directory.Exists(root))
            {
                error = "'" + root + "' does not exist.";
                return new List<string>();
            }

            return DragnetEngine.TrimRoot(Directory.GetFiles(root, "*", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')), root);
        }

        protected override IDragnetFileOps CreateFileOps()
        {
            return new SystemDragnetFileOps();
        }
    }
}
