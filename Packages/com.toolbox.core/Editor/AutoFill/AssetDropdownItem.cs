#nullable enable
namespace Toolbox.Core.Editor
{
    /// <summary>One entry in the AutoFillAsset drop-down. A null or empty Guid is the "None" entry.</summary>
    internal sealed class AssetDropdownItem
    {
        public AssetDropdownItem(string guid, string name, string path)
        {
            Guid = guid;
            Name = name;
            Path = path;
        }

        public string Guid { get; }
        public string Name { get; }
        public string Path { get; }

        public bool IsNone => string.IsNullOrEmpty(Guid);
    }
}
