#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A bucket of audio clips.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Bucket/Audio Bucket", order = (int)MenuOrder.Bucket)]
    public class AudioBucket : GenericAssetBucket<AudioClip>
    {
    }
}
