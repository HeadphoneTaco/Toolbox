#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for prefab-reference buckets: source folders, Force Refresh and the list of references.</summary>
    [CustomEditor(typeof(BaseAssetReferenceBucket), true)]
    public class AssetRefBucketEditor : Editor<BaseAssetReferenceBucket>
    {
        private static readonly string[] Hidden = { "_sources", "_assetRefs", "_manualUpdate", "_ignoredGuids" };

        public override VisualElement CreateInspectorGUI()
        {
            return BucketInspectorBuilder.Build(
                Target,
                serializedObject,
                Hidden,
                () => Target.ManualUpdate,
                value => Target.ManualUpdate = value,
                () => Target.EDITOR_Sources,
                OnSourcesChanged,
                () => AssetBucketWatcher.FindReferences(Target, null, true),
                GetRows,
                callback => Target.EDITOR_Updated += callback,
                callback => Target.EDITOR_Updated -= callback);
        }

        private void OnSourcesChanged()
        {
            Target.EDITOR_SourcesUpdated();
            AssetBucketWatcher.FindReferences(Target);
        }

        private List<BucketRow> GetRows()
        {
            return Target.AssetRefs
                .Select(a => new BucketRow(a.Name, BucketInspectorBuilder.FolderOf(AssetDatabase.GUIDToAssetPath(a.Guid)), a.AssetRef.asset))
                .ToList();
        }
    }
}
