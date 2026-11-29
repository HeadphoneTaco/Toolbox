#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>A bucket of lazily loaded asset references, refilled from source folders by the bucket watcher.</summary>
    public abstract class BaseAssetReferenceBucket : BaseBucket, IAssetBucket
    {
        [FormerlySerializedAs("m_Sources")] [SerializeField] private List<Object?>? _sources;
        [FormerlySerializedAs("m_AssetRefs")] [SerializeField] private List<LazyAssetReference>? _assetRefs;
        [FormerlySerializedAs("m_ManualUpdate")] [SerializeField] private bool _manualUpdate;
        [FormerlySerializedAs("m_IgnoredGuids")] [SerializeField] private List<string>? _ignoredGuids;

        public List<LazyAssetReference> AssetRefs => UnityUtils.GetOrSet(ref _assetRefs, () => new List<LazyAssetReference>())!;

        public List<string> IgnoredGuids
        {
            get => UnityUtils.GetOrSet(ref _ignoredGuids, () => new List<string>())!;
            set => _ignoredGuids = value;
        }

        public abstract Type AssetType { get; }

        public abstract Type AssetSearchType { get; }

        public bool ManualUpdate
        {
            get => _manualUpdate;
            set => _manualUpdate = value;
        }

        public override string[] ItemNames => AssetRefs.Select(r => r.Name).ToArray();

        public override bool Has(string itemName)
        {
            return AssetRefs.Any(r => HasAsset(r, itemName));
        }

        protected virtual bool HasAsset(LazyAssetReference reference, string searchName)
        {
            return reference.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase);
        }

#if UNITY_EDITOR
        [NonSerialized] private List<string>? _editorSourcePaths;

        public List<Object?> EDITOR_Sources => UnityUtils.GetOrSet(ref _sources, () => new List<Object?> { null })!;

        public List<string> EDITOR_SourcePaths => UnityUtils.GetOrSet(ref _editorSourcePaths, () => EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToList())!;

        public List<string> EDITOR_Guids => AssetRefs.Select(a => a.Guid).ToList();

        public event Action? EDITOR_Updated;
        public event Action<LazyAssetReference>? EDITOR_PreItemRemove;
        public event Action<LazyAssetReference>? EDITOR_OnItemAdded;

        public abstract void EDITOR_Clear();

        public virtual void EDITOR_Sort()
        {
            AssetRefs.Sort((a, b) => string.CompareOrdinal(a.Guid, b.Guid));
            EDITOR_RaiseUpdated();
        }

        public abstract bool EDITOR_CanAdd(Object? asset);

        public abstract string? EDITOR_GetAssetUserData(Object? asset);

        public bool EDITOR_TryAdd(List<string> guidsToAdd)
        {
            bool addedItems = false;
            foreach (string guid in guidsToAdd)
            {
                bool added = false;
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (CanBeType(assetPath, AssetSearchType))
                {
                    Object? objectToAdd = AssetDatabase.LoadAssetAtPath(assetPath, AssetSearchType);
                    if (objectToAdd != null && EDITOR_CanAdd(objectToAdd))
                    {
                        added = true;
                        EDITOR_ForceAdd(objectToAdd, guid);
                    }
                }

                if (added)
                {
                    addedItems = true;
                }
                else
                {
                    IgnoredGuids.Add(guid);
                }

                // Dump what was just loaded if it was not already open, to keep memory use low.
                EditorUtility.UnloadUnusedAssetsImmediate();
            }

            return addedItems;
        }

        public void EDITOR_ForceAdd(Object objectToAdd, string guid)
        {
            LazyAssetReference newLazyRef = new LazyAssetReference(objectToAdd, EDITOR_GetAssetName(objectToAdd), guid, EDITOR_GetAssetUserData(objectToAdd));
            AssetRefs.Add(newLazyRef);
            EDITOR_OnItemAdded?.Invoke(newLazyRef);
        }

        public abstract bool EDITOR_IsMissingOrInvalid(string path);

        public abstract string EDITOR_GetAssetName(Object? asset);

        public int EDITOR_Remove(List<string> guids)
        {
            return AssetRefs.RemoveAll(a =>
            {
                bool shouldRemove = guids.Contains(a.Guid);

                if (shouldRemove)
                {
                    EDITOR_PreItemRemove?.Invoke(a);
                }

                return shouldRemove;
            });
        }

        public bool EDITOR_IsValidDirectory(string? path)
        {
            return path != null && EDITOR_SourcePaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }

        public void EDITOR_SourcesUpdated()
        {
            _editorSourcePaths = null;
        }

        public void EDITOR_RaiseUpdated()
        {
            EDITOR_Updated?.Invoke();
        }

        public bool EDITOR_UpdateAssets(string[]? updatedFiles)
        {
            bool bucketUpdated = false;

            if (updatedFiles != null)
            {
                List<string> guidsToRemove = new List<string>();
                foreach (string updatedFile in updatedFiles)
                {
                    if (!EDITOR_IsValidDirectory(updatedFile))
                    {
                        continue;
                    }

                    string guid = AssetDatabase.AssetPathToGUID(updatedFile);
                    bool isValid = false;

                    if (CanBeType(updatedFile, AssetSearchType))
                    {
                        Object? objectToAdd = AssetDatabase.LoadAssetAtPath(updatedFile, AssetSearchType);

                        // An asset that is not in the ignored list is already in the bucket.
                        if (objectToAdd != null && EDITOR_CanAdd(objectToAdd))
                        {
                            isValid = true;

                            if (IgnoredGuids.Remove(guid))
                            {
                                bucketUpdated = true;
                                EDITOR_ForceAdd(objectToAdd, guid);
                            }
                        }
                    }

                    if (!isValid)
                    {
                        guidsToRemove.Add(guid);
                        IgnoredGuids.Add(guid);
                    }

                    EditorUtility.UnloadUnusedAssetsImmediate();
                }

                if (guidsToRemove.Count != 0 && EDITOR_Remove(guidsToRemove) != 0)
                {
                    bucketUpdated = true;
                }
            }

            // Update any asset names that may have changed.
            foreach (LazyAssetReference assetReference in AssetRefs)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(assetReference.Guid);
                string assetName = Path.GetFileNameWithoutExtension(assetPath);
                if (assetReference.Name != assetName)
                {
                    assetReference.Name = assetName;
                    bucketUpdated = true;
                }
            }

            return bucketUpdated;
        }

        protected static bool CanBeType(string path, Type testType)
        {
            Type? assetType = AssetDatabase.GetMainAssetTypeAtPath(path);

            if (assetType == null)
            {
                return false;
            }

            if (assetType == testType || assetType.IsSubclassOf(testType))
            {
                return true;
            }

            return assetType == typeof(GameObject) && typeof(Component).IsAssignableFrom(testType);
        }
#endif
    }
}
