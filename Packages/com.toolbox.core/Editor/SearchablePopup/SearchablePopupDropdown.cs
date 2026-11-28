#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>One row of <see cref="SearchablePopupDropdown"/>: a pickable label or the "create new" entry.</summary>
    internal sealed class SearchablePopupEntry : AdvancedDropdownItem
    {
        public SearchablePopupEntry(string name, int index, bool isCreate)
            : base(name)
        {
            Index = index;
            IsCreate = isCreate;
        }

        /// <summary>Index into the caller's label array; -1 for groups and the create entry.</summary>
        public int Index { get; }

        public bool IsCreate { get; }
    }

    /// <summary>
    /// Searchable, grouped drop-down (AdvancedDropdown) for a list of '/' separated labels, with an
    /// optional "Create new..." entry at the top.
    /// </summary>
    internal sealed class SearchablePopupDropdown : AdvancedDropdown
    {
        internal const string CreateEntryName = "Create new...";

        private readonly PopupTreeBuilder.Result _tree;
        private readonly Action<int> _onSelected;
        private readonly Action? _onCreate;

        public SearchablePopupDropdown(IReadOnlyList<GUIContent> labels, Action<int> onSelected, Action? onCreate, float minWidth)
            : base(new AdvancedDropdownState())
        {
            _tree = PopupTreeBuilder.Build(labels);
            _onSelected = onSelected;
            _onCreate = onCreate;
            minimumSize = new Vector2(Mathf.Max(220f, minWidth), 260f);
        }

        /// <summary>Paths already in the list, used to refuse a duplicate name when creating.</summary>
        public IEnumerable<string> ExistingPaths
        {
            get
            {
                foreach (PopupTreeNode leaf in _tree.Leaves)
                {
                    yield return leaf.Path;
                }
            }
        }

        public IReadOnlyList<int> Duplicates => _tree.Duplicates;

        protected override AdvancedDropdownItem BuildRoot()
        {
            AdvancedDropdownItem root = new AdvancedDropdownItem("Select");
            if (_onCreate != null)
            {
                root.AddChild(new SearchablePopupEntry(CreateEntryName, -1, true));
            }

            foreach (PopupTreeNode node in _tree.Roots)
            {
                root.AddChild(ToItem(node));
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            // Unity replaces AdvancedDropdownItem.id once the window opens, so the choice is read
            // from the row itself (same reason as AssetDropdown).
            if (item is not SearchablePopupEntry entry)
            {
                return;
            }

            if (entry.IsCreate)
            {
                _onCreate?.Invoke();
            }
            else if (entry.Index >= 0)
            {
                _onSelected(entry.Index);
            }
        }

        private static AdvancedDropdownItem ToItem(PopupTreeNode node)
        {
            SearchablePopupEntry item = new SearchablePopupEntry(node.Name, node.Index, false);
            if (node.Content?.image is Texture2D icon)
            {
                item.icon = icon;
            }

            foreach (PopupTreeNode child in node.Children)
            {
                item.AddChild(ToItem(child));
            }

            return item;
        }
    }
}
