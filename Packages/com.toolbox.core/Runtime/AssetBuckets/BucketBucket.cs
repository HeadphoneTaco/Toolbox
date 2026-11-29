#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A bucket of other buckets.</summary>
    [CreateAssetMenu(fileName = "Buckets", menuName = "Toolbox/Bucket/Bucket of Buckets", order = (int)MenuOrder.Bucket)]
    public class BucketBucket : GenericAssetBucket<BaseBucket>
    {
    }
}
