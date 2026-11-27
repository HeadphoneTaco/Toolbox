#nullable enable
using UnityEditor.IMGUI.Controls;

namespace Toolbox.Core.Editor
{
    /// <summary>One row in <see cref="AssetDropdown"/>, carrying the asset it stands for.</summary>
    internal sealed class AssetDropdownEntry : AdvancedDropdownItem
    {
        public AssetDropdownEntry(AssetDropdownItem asset)
            : base(asset.Name)
        {
            Asset = asset;
        }

        public AssetDropdownItem Asset { get; }
    }
}
