#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for asset buckets: source folders, Force Refresh and the list of assets found.</summary>
    [CustomEditor(typeof(BaseAssetBucket), true)]
    public class AssetBucketEditor : Editor<BaseAssetBucket>
    {
        private static readonly string[] Hidden = { "_sources", "_assetRefs", "_manualUpdate" };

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
            return Target.EDITOR_Objects
                .Select(a => new BucketRow(Target.EDITOR_GetAssetName(a), BucketInspectorBuilder.FolderOf(a ? AssetDatabase.GetAssetPath(a) : null), a))
                .ToList();
        }
    }
}
