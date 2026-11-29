#nullable enable
using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>A lazy asset-reference bucket for one asset type.</summary>
    public abstract class GenericAssetReferenceBucket<T> : BaseAssetReferenceBucket where T : Object
    {
        public override Type AssetType => typeof(T);

        public override Type AssetSearchType => typeof(T);

        public T[] Items
        {
            get
            {
                try
                {
                    return AssetRefs.Select(a => a.AssetRef.asset).Cast<T>().ToArray();
                }
                catch (Exception e)
                {
                    Debug.LogException(e, this);
                    throw;
                }
            }
        }

        public virtual T? Get(string assetName)
        {
            return (T?)AssetRefs.FirstOrDefault(a => a != null && a.Name.Equals(assetName, StringComparison.OrdinalIgnoreCase))?.AssetRef.asset;
        }

        protected virtual string GetName(T asset)
        {
            return asset.name;
        }

#if UNITY_EDITOR
        public override void EDITOR_Clear()
        {
            AssetRefs.Clear();
        }

        public override bool EDITOR_IsMissingOrInvalid(string path)
        {
            // A path outside the sources is never missing.
            if (!EDITOR_IsValidDirectory(path))
            {
                return false;
            }

            string guid = AssetDatabase.AssetPathToGUID(path);
            T? asset = AssetDatabase.LoadAssetAtPath<T>(path);

            // Already held: missing when it has become invalid. Not held: missing when it could be added.
            bool result = AssetRefs.Any(r => r.Guid != null && r.Guid.Equals(guid))
                ? !EDITOR_CanAdd(asset)
                : EDITOR_CanAdd(asset);

            // Dump what was just loaded if it was not already open, to keep memory use low.
            asset = null;
            EditorUtility.UnloadUnusedAssetsImmediate();
            return result;
        }

        public override string EDITOR_GetAssetName(Object? asset)
        {
            return asset && asset is T typedAsset ? GetName(typedAsset) : $"None ({AssetType.Name})";
        }

        private T? EDITOR_GetTypedAsset(Object? asset)
        {
            GameObject? go = asset as GameObject;

            if (go != null && typeof(Component).IsAssignableFrom(typeof(T)))
            {
                return go.GetComponent<T>();
            }

            return asset as T;
        }

        public override bool EDITOR_CanAdd(Object? asset)
        {
            return EDITOR_GetTypedAsset(asset);
        }

        public override string? EDITOR_GetAssetUserData(Object? asset)
        {
            return null;
        }
#endif
    }
}
