#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>An asset bucket for one asset type. Game code reads <see cref="Items"/> or <see cref="Get"/> without Resources.</summary>
    public abstract class GenericAssetBucket<T> : BaseAssetBucket where T : Object
    {
        public override Type AssetType => typeof(T);

        public override Type AssetSearchType => typeof(T);

        public T[] Items
        {
            get
            {
                try
                {
                    return AssetRefs.Where(a =>
                    {
                        if (!a.Asset)
                        {
                            Debug.LogWarning($"MISSING REFERENCE: {name} has a missing reference to {a.Name}. This bucket should be refreshed. Click me to select this bucket.\n{this.FullName(Toolbox.Core.FullName.Parts.AssetPath)}", this);
                        }

                        return a.Asset;
                    }).Select(a => a.Asset).Cast<T>().ToArray();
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
            return (T?)AssetRefs.FirstOrDefault(a => a != null && a.Name.Equals(assetName, StringComparison.OrdinalIgnoreCase))?.Asset;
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
            if (AssetRefs.Any(r => r.Guid != null && r.Guid.Equals(guid)))
            {
                return !EDITOR_CanAdd(asset);
            }

            return EDITOR_CanAdd(asset);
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
                // Only get the component when T is a Component.
                return go.GetComponent<T>();
            }

            return asset as T;
        }

        public override bool EDITOR_CanAdd(Object? asset)
        {
            return EDITOR_GetTypedAsset(asset);
        }

        public override void EDITOR_TryAdd(Object? asset)
        {
            T? typedAsset = EDITOR_GetTypedAsset(asset);

            if (typedAsset && AssetRefs.All(a => a.Asset != typedAsset))
            {
                string path = AssetDatabase.GetAssetPath(asset);
                string guid = AssetDatabase.AssetPathToGUID(path);
                AssetRefs.Add(new AssetReference(typedAsset, EDITOR_GetAssetName(typedAsset), guid));
            }
        }

        public override void EDITOR_ForceAdd(List<Object?> newObjects)
        {
            foreach (Object? asset in newObjects)
            {
                string path = AssetDatabase.GetAssetPath(asset);
                string guid = AssetDatabase.AssetPathToGUID(path);
                AssetRefs.Add(new AssetReference(asset, EDITOR_GetAssetName(asset), guid));
            }
        }

        public override void EDITOR_Sort(Comparison<Object?> comparer)
        {
            AssetRefs.Sort((a1, a2) => comparer.Invoke(a1.Asset, a2.Asset));
            EDITOR_RaiseUpdated();
        }
#endif
    }
}
