#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>A folder or file in the "where everything ends up" preview tree.</summary>
    public class DragnetPreviewNode
    {
        private readonly List<DragnetPreviewNode> _children = new List<DragnetPreviewNode>();
        private readonly Dictionary<string, DragnetPreviewNode> _byKey = new Dictionary<string, DragnetPreviewNode>(StringComparer.OrdinalIgnoreCase);

        private DragnetPreviewNode(string name, string path, DragnetChange? change)
        {
            Name = name;
            Path = path;
            Change = change;
        }

        public string Name { get; }

        /// <summary>The path from the root, using '/'. The root's path is its name.</summary>
        public string Path { get; }

        /// <summary>The change for a file node; null for a folder.</summary>
        public DragnetChange? Change { get; }

        public bool IsFolder => Change == null;

        /// <summary>Folders first, then files, each sorted by name ignoring case.</summary>
        public IReadOnlyList<DragnetPreviewNode> Children => _children;

        /// <summary>True when this node or anything below it has a conflict.</summary>
        public bool HasConflict
        {
            get
            {
                if (Change != null)
                {
                    return Change.HasConflict;
                }

                foreach (DragnetPreviewNode child in _children)
                {
                    if (child.HasConflict)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public static DragnetPreviewNode Build(string rootName, IEnumerable<DragnetChange> changes)
        {
            DragnetPreviewNode root = new DragnetPreviewNode(rootName, rootName, null);
            foreach (DragnetChange change in changes)
            {
                string[] pieces = change.DestinationPath.Split('/', '\\');
                DragnetPreviewNode folder = root;
                for (int i = 0; i < pieces.Length; i++)
                {
                    bool isFile = i == pieces.Length - 1;
                    string key = (isFile ? "f:" : "d:") + pieces[i];
                    if (isFile || !folder._byKey.TryGetValue(key, out DragnetPreviewNode? child))
                    {
                        // Files always get their own node, so two files that share a target name both show (one marked as a conflict).
                        child = new DragnetPreviewNode(pieces[i], folder.Path + "/" + pieces[i], isFile ? change : null);
                        folder._byKey[key] = child;
                        folder._children.Add(child);
                    }

                    folder = child;
                }
            }

            root.SortRecursive();
            return root;
        }

        private void SortRecursive()
        {
            // OrderBy is stable, so two files with the same name keep the order the changes came in.
            List<DragnetPreviewNode> sorted = _children
                .OrderBy(n => n.IsFolder ? 0 : 1)
                .ThenBy(n => n.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(n => n.Name, StringComparer.Ordinal)
                .ToList();
            _children.Clear();
            _children.AddRange(sorted);

            foreach (DragnetPreviewNode child in _children)
            {
                child.SortRecursive();
            }
        }
    }
}
