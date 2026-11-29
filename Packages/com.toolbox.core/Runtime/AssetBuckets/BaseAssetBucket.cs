#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>A bucket whose list of assets is refilled from source folders by the bucket watcher.</summary>
    public abstract class BaseAssetBucket : BaseBucket, IAssetBucket
    {
        [FormerlySerializedAs("m_Sources")] [SerializeField] private List<Object?>? _sources;
        [FormerlySerializedAs("m_AssetRefs")] [SerializeField] private List<AssetReference>? _assetRefs;
        [FormerlySerializedAs("m_ManualUpdate")] [SerializeField] private bool _manualUpdate;

        public List<AssetReference> AssetRefs => UnityUtils.GetOrSet(ref _assetRefs, () => new List<AssetReference>())!;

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

        protected virtual bool HasAsset(AssetReference reference, string searchName)
        {
            return reference.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase);
        }

#if UNITY_EDITOR
        [NonSerialized] private List<string>? _editorSourcePaths;

        public List<Object?> EDITOR_Sources => UnityUtils.GetOrSet(ref _sources, () => new List<Object?> { null })!;

        public List<string> EDITOR_SourcePaths => UnityUtils.GetOrSet(ref _editorSourcePaths, () => EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToList())!;

        public List<Object?> EDITOR_Objects => AssetRefs.Select(a => a.Asset).ToList();

        public event Action? EDITOR_Updated;

        public abstract void EDITOR_Clear();

        public abstract void EDITOR_Sort(Comparison<Object?> comparer);

        public abstract bool EDITOR_CanAdd(Object? asset);

        public abstract void EDITOR_TryAdd(Object? asset);

        public abstract void EDITOR_ForceAdd(List<Object?> newObjects);

        public abstract bool EDITOR_IsMissingOrInvalid(string path);

        public abstract string EDITOR_GetAssetName(Object? asset);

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
#endif
    }
}
