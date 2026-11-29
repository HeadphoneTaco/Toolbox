#nullable enable
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Toolbox.Core
{
    /// <summary>What the bucket watcher needs from a bucket that fills itself from source folders.</summary>
    public interface IAssetBucket
    {
        /// <summary>When true the watcher leaves this bucket alone; only Force Refresh updates it.</summary>
        bool ManualUpdate { get; }

#if UNITY_EDITOR
        List<Object?> EDITOR_Sources { get; }

        bool EDITOR_IsValidDirectory(string? path);

        bool EDITOR_IsMissingOrInvalid(string path);
#endif
    }
}
