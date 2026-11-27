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
                root.AddChild(new AssetDropdownEntry(_items[i]));
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            // Unity replaces AdvancedDropdownItem.id once the window opens, so the chosen
            // asset is read from the row itself instead of being looked up by id.
            if (item is AssetDropdownEntry entry)
            {
                _onSelected(entry.Asset);
            }
        }
    }
}
