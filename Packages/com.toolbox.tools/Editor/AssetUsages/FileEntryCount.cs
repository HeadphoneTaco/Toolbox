#nullable enable
namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>A file together with how many other files use it.</summary>
    public class FileEntryCount : FileEntry
    {
        public int ReferenceCount { get; set; }
    }
}
