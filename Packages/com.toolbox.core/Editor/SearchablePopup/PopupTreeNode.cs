#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>One entry in a searchable pop-up tree: either a group (no index) or a pickable leaf.</summary>
    internal sealed class PopupTreeNode
    {
        private readonly List<PopupTreeNode> _children = new List<PopupTreeNode>();

        public PopupTreeNode(string name, string path, int index, GUIContent? content)
        {
            Name = name;
            Path = path;
            Index = index;
            Content = content;
        }

        /// <summary>Last segment of the path, shown in the row.</summary>
        public string Name { get; }

        /// <summary>Full '/' separated path of this node.</summary>
        public string Path { get; }

        /// <summary>Index into the caller's label array, or -1 for a group.</summary>
        public int Index { get; }

        /// <summary>The original label (icon, tooltip) for a leaf; null for a group.</summary>
        public GUIContent? Content { get; }

        public bool IsLeaf => Index >= 0;

        public IReadOnlyList<PopupTreeNode> Children => _children;

        internal void Add(PopupTreeNode child)
        {
            _children.Add(child);
        }
    }
}
