#nullable enable
using System;
using Object = UnityEngine.Object;

namespace Toolbox.Core
{
    /// <summary>One entry of an asset bucket: the asset, its lower-case name and its GUID.</summary>
    [Serializable]
    public class AssetReference
    {
        public string Name;
        public string Guid;
        public Object? Asset;

        public AssetReference(Object? asset, string name, string guid)
        {
            Asset = asset;
            Name = name.ToLowerInvariant();
            Guid = guid;
        }
    }
}
