#nullable enable
using System;

namespace Toolbox.Core
{
    /// <summary>
    /// Flags passed to the <c>FullName()</c> extension method to say which parts of the name to print.
    /// Lives in its own static class so that callers write <c>FullName.Parts</c> rather than the longer
    /// <c>FullNameExtensions</c>.
    /// </summary>
    public static class FullName
    {
        [Flags]
        public enum Parts
        {
            TypeName = 1 << 0,
            FullTypeName = 1 << 1 | TypeName,
            Name = 1 << 2,
            FullScenePath = 1 << 3 | Name,
            AssetPath = 1 << 4,
            SiblingIndex = 1 << 5,

            Default = FullTypeName | FullScenePath,
            UniqueName = Name | SiblingIndex,
            UniquePath = FullScenePath | SiblingIndex,
            FullSceneOrAssetPath = FullScenePath | AssetPath,
            All = FullSceneOrAssetPath | FullTypeName
        }
    }
}
