#nullable enable
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>One line of a bucket inspector's asset list.</summary>
    internal sealed class BucketRow
    {
        public string Name { get; }

        /// <summary>The asset's folder, without the leading "Assets/".</summary>
        public string Folder { get; }

        public Object? Asset { get; }

        public BucketRow(string name, string folder, Object? asset)
        {
            Name = name;
            Folder = folder;
            Asset = asset;
        }
    }
}
