#nullable enable
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>A bucket of text assets.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Bucket/Text Asset Bucket", order = (int)MenuOrder.Bucket)]
    public class TextAssetBucket : GenericAssetBucket<TextAsset>
    {
#if UNITY_EDITOR
        public override bool EDITOR_CanAdd(Object? asset)
        {
            return asset && !Directory.Exists(AssetDatabase.GetAssetPath(asset)) && base.EDITOR_CanAdd(asset);
        }
#endif
    }
}
