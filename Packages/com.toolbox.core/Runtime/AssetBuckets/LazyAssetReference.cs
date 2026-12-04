#nullable enable
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Core
{
    /// <summary>One entry of a prefab-reference bucket. The asset loads only when read, so the bucket stays light.</summary>
    [Serializable]
    public class LazyAssetReference
    {
        public string Name;
        public string Guid;
        public LazyLoadReference<Object> AssetRef;
        public string? UserData;

        public LazyAssetReference(Object? asset, string name, string guid, string? userData)
        {
            AssetRef = default;
            if (asset is not null)
            {
                AssetRef.asset = asset;
            }

            Name = name;
            Guid = guid;
            UserData = userData;
        }
    }
}
