#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Keeps every asset bucket up to date: when assets change it refills the buckets whose source folders were touched.
    /// Does nothing when scanning is switched off on the Toolbox settings page. Derived from CoreUtils AssetBucketWatcher.
    /// </summary>
    public static class AssetBucketWatcher
    {
        private static bool _willSaveAssets;
        private static BaseAssetBucket[] _assetBuckets = Array.Empty<BaseAssetBucket>();
        private static string[]? _lastAssetBuckets;
        private static BaseAssetReferenceBucket[] _assetRefBuckets = Array.Empty<BaseAssetReferenceBucket>();
        private static string[]? _lastAssetRefBuckets;

        private static IEnumerable<BaseAssetBucket> AssetBuckets
        {
            get
            {
                string[] newBuckets = AssetDatabase.FindAssets($"t:{nameof(BaseAssetBucket)}");

                if (_lastAssetBuckets == null || !newBuckets.IsEqual(_lastAssetBuckets) || _assetBuckets.Any(b => !b))
                {
                    _lastAssetBuckets = newBuckets;
                    _assetBuckets = newBuckets
                        .Select(AssetDatabase.GUIDToAssetPath)
                        .Select(AssetDatabase.LoadAssetAtPath<BaseAssetBucket>)
                        .ToArray();
                }

                return _assetBuckets;
            }
        }

        private static IEnumerable<BaseAssetReferenceBucket> AssetRefBuckets
        {
            get
            {
                string[] newBuckets = AssetDatabase.FindAssets($"t:{nameof(BaseAssetReferenceBucket)}");

                if (_lastAssetRefBuckets == null || !newBuckets.IsEqual(_lastAssetRefBuckets) || _assetRefBuckets.Any(b => !b))
                {
                    _lastAssetRefBuckets = newBuckets;
                    _assetRefBuckets = newBuckets
                        .Select(AssetDatabase.GUIDToAssetPath)
                        .Select(AssetDatabase.LoadAssetAtPath<BaseAssetReferenceBucket>)
                        .ToArray();
                }

                return _assetRefBuckets;
            }
        }

        [InitializeOnLoadMethod]
        public static void Init()
        {
            AssetChangeHub.Changed -= OnDatabaseChanged;
            AssetChangeHub.Changed += OnDatabaseChanged;
        }

        internal static void OnDatabaseChanged(AssetChanges changes)
        {
            if (ToolboxSettings.DisableAssetBucketScanning)
            {
                return;
            }

            // Do not run while compiling or building.
            if (EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer)
            {
                return;
            }

            HashSet<string> changedDirectories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            changes.Imported.ForEach(f => AddPath(f, changedDirectories));
            changes.Deleted.ForEach(f => AddPath(f, changedDirectories));
            changes.MovedFrom.ForEach(f => AddPath(f, changedDirectories));
            changes.MovedTo.ForEach(f => AddPath(f, changedDirectories));

            AssetBuckets.ForEach(b => FindReferencesIfChanged(b, changes, changedDirectories));
            AssetRefBuckets.ForEach(b => FindReferencesIfChanged(b, changes, changedDirectories));
        }

        private static void FindReferencesIfChanged(BaseAssetBucket bucket, AssetChanges changes, HashSet<string> changedDirectories)
        {
            if (!HasChangedReferences(bucket, changes, changedDirectories))
            {
                return;
            }

            string[] sourcePaths = bucket.EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToArray();
            FindReferences(bucket, sourcePaths, true);
        }

        private static void FindReferencesIfChanged(BaseAssetReferenceBucket bucket, AssetChanges changes, HashSet<string> changedDirectories)
        {
            if (!HasChangedReferences(bucket, changes, changedDirectories))
            {
                return;
            }

            FindReferences(bucket, updatedFiles: changes.Imported);
        }

        private static bool HasChangedReferences<T>(T? bucket, AssetChanges changes, HashSet<string> changedDirectories) where T : class, IAssetBucket
        {
            // Skip a bucket that was deleted.
            if (bucket == null || (bucket is Object unityObject && !unityObject))
            {
                return false;
            }

            // Skip a bucket that is updated by hand.
            if (bucket.ManualUpdate)
            {
                return false;
            }

            // Skip when no source folder is among the changed folders.
            if (!changedDirectories.Any(bucket.EDITOR_IsValidDirectory))
            {
                return false;
            }

            // Skip when every imported file is already held, or cannot be held.
            if (changes.MovedFrom.Length == 0 && changes.MovedTo.Length == 0 && changes.Deleted.Length == 0 && changes.Imported.Length < 50)
            {
                if (!changes.Imported.Any(bucket.EDITOR_IsMissingOrInvalid))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Refills the bucket from its source folders. Returns true when the bucket changed.</summary>
        public static bool FindReferences(BaseAssetBucket bucket, string[]? sourcePaths = null, bool skipIfUnchanged = false)
        {
            sourcePaths ??= bucket.EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToArray();

            List<Object?> newObjects = new List<Object?>();

            // With no source folder nothing is found (an empty folder list would search the whole project).
            if (sourcePaths.Length > 0)
            {
                string filter = bucket.AssetSearchType.IsSubclassOf(typeof(Component)) ? "t:GameObject" : "t:" + bucket.AssetSearchType.Name;

                newObjects = AssetDatabase
                    .FindAssets(filter, sourcePaths)
                    .OrderBy(guid => guid)
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Where(p => CanBeType(p, bucket.AssetSearchType))
                    .Select(p => AssetDatabase.LoadAssetAtPath(p, bucket.AssetSearchType))
                    .Where(o => o && bucket.EDITOR_CanAdd(o))
                    .Cast<Object?>()
                    .ToList();
            }

            // Skip when the new list matches what the bucket already holds.
            if (skipIfUnchanged && BucketIsUnchanged(bucket, newObjects))
            {
                return false;
            }

            bucket.EDITOR_Clear();
            bucket.EDITOR_ForceAdd(newObjects);
            bucket.EDITOR_Sort(AssetGuidSorter);
            EditorUtility.SetDirty(bucket);
            SaveAssetsDelayed();
            Debug.Log($"<color=#6699cc>AssetBuckets</color>: Updated {bucket.name}", bucket);
            return true;
        }

        /// <summary>Updates a reference bucket. With <paramref name="forceRefresh"/> it is cleared and refilled. Returns true when it changed.</summary>
        public static bool FindReferences(BaseAssetReferenceBucket bucket, string[]? updatedFiles = null, bool forceRefresh = false)
        {
            // The update frees unused assets to keep memory low; keep the bucket itself from being freed meanwhile.
            HideFlags oldFlags = bucket.hideFlags;
            bucket.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            try
            {
                return UpdateReferences(bucket, updatedFiles, forceRefresh);
            }
            finally
            {
                if (bucket)
                {
                    bucket.hideFlags = oldFlags;
                }
            }
        }

        private static bool UpdateReferences(BaseAssetReferenceBucket bucket, string[]? updatedFiles, bool forceRefresh)
        {
            string[] sourcePaths = bucket.EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToArray();

            string filter = bucket.AssetSearchType.IsSubclassOf(typeof(Component)) ? "t:GameObject" : "t:" + bucket.AssetSearchType.Name;

            List<string> updatedGuids = sourcePaths.Length == 0
                ? new List<string>()
                : AssetDatabase.FindAssets(filter, sourcePaths).OrderBy(guid => guid).ToList();

            List<string> bucketGuids = bucket.EDITOR_Guids;
            List<string> removedGuids = forceRefresh ? bucketGuids : bucketGuids.Except(updatedGuids).ToList();
            List<string> newGuids = forceRefresh ? updatedGuids : updatedGuids.Except(bucketGuids).ToList();

            if (!forceRefresh)
            {
                newGuids = newGuids.Except(bucket.IgnoredGuids).ToList();
            }
            else
            {
                bucket.IgnoredGuids = new List<string>();
            }

            bool bucketUpdated = false;

            if (removedGuids.Count != 0)
            {
                bucket.EDITOR_Remove(removedGuids);
                bucketUpdated = true;
            }

            if (newGuids.Count != 0)
            {
                bucketUpdated |= bucket.EDITOR_TryAdd(newGuids);
            }

            if (!forceRefresh)
            {
                bucketUpdated |= bucket.EDITOR_UpdateAssets(updatedFiles);
            }

            if (bucketUpdated)
            {
                bucket.EDITOR_Sort();
                EditorUtility.SetDirty(bucket);
                SaveAssetsDelayed();
                Debug.Log($"<color=#6699cc>AssetBuckets</color>: Updated {bucket.name}", bucket);
                return true;
            }

            return false;
        }

        private static bool BucketIsUnchanged(BaseAssetBucket bucket, List<Object?> newObjects)
        {
            if (newObjects.Count != bucket.AssetRefs.Count)
            {
                return false;
            }

            for (int i = 0; i < bucket.AssetRefs.Count; i++)
            {
                if (newObjects[i] != bucket.AssetRefs[i].Asset)
                {
                    return false;
                }

                string assetName = bucket.EDITOR_GetAssetName(newObjects[i]).ToLowerInvariant();
                if (assetName != bucket.AssetRefs[i].Name)
                {
                    return false;
                }
            }

            return true;
        }

        private static void AddPath(string filePath, HashSet<string> changePaths)
        {
            string? path = GetParentDirectory(filePath);

            while (!string.IsNullOrEmpty(path) && !changePaths.Contains(path))
            {
                changePaths.Add(path);
                path = GetParentDirectory(path);
            }
        }

        private static string? GetParentDirectory(string path)
        {
            int index = path.LastIndexOf('/');
            return index <= 0 ? null : path.Substring(0, index);
        }

        private static void SaveAssetsDelayed()
        {
            if (_willSaveAssets)
            {
                return;
            }

            _willSaveAssets = true;
            EditorApplication.delayCall += SaveAssets;
        }

        private static void SaveAssets()
        {
            if (_willSaveAssets)
            {
                _willSaveAssets = false;
                AssetDatabase.SaveAssets();
            }
        }

        private static bool CanBeType(string path, Type testType)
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

        private static int AssetGuidSorter(Object? a, Object? b)
        {
            if (a && b &&
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(a, out string aGuid, out long _) &&
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(b, out string bGuid, out long _))
            {
                return string.CompareOrdinal(aGuid, bGuid);
            }

            return string.Compare(a ? a!.name : "", b ? b!.name : "", StringComparison.OrdinalIgnoreCase);
        }
    }
}
