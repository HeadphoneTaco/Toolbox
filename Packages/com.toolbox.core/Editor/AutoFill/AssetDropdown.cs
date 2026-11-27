#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Searchable drop-down (AdvancedDropdown) listing assets. Opened from a UI Toolkit button.</summary>
    internal sealed class AssetDropdown : AdvancedDropdown
    {
        private readonly IReadOnlyList<AssetDropdownItem> _items;
        private readonly Action<AssetDropdownItem> _onSelected;

        public AssetDropdown(IReadOnlyList<AssetDropdownItem> items, Action<AssetDropdownItem> onSelected)
            : base(new AdvancedDropdownState())
        {
            _items = items;
            _onSelected = onSelected;
            minimumSize = new Vector2(220f, 260f);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            AdvancedDropdownItem root = new AdvancedDropdownItem("Assets");
            for (int i = 0; i < _items.Count; i++)
            {
                AdvancedDropdownItem entry = new AdvancedDropdownItem(_items[i].Name) { id = i };
                root.AddChild(entry);
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item.id >= 0 && item.id < _items.Count)
            {
                _onSelected(_items[item.id]);
            }
        }
    }
}
