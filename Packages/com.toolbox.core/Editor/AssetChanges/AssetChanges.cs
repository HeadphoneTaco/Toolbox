#nullable enable
using System;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// An immutable batch of asset changes. Derived from CoreUtils (MIT, see Third Party Notices.md).
    /// </summary>
    public sealed class AssetChanges
    {
        /// <summary>Paths that were imported or reimported.</summary>
        public string[] Imported { get; }

        /// <summary>Paths that were deleted.</summary>
        public string[] Deleted { get; }

        /// <summary>Old paths of moved assets.</summary>
        public string[] MovedFrom { get; }

        /// <summary>New paths of moved assets.</summary>
        public string[] MovedTo { get; }

        public AssetChanges(string[]? imported, string[]? deleted, string[]? movedFrom, string[]? movedTo)
        {
            Imported = Copy(imported);
            Deleted = Copy(deleted);
            MovedFrom = Copy(movedFrom);
            MovedTo = Copy(movedTo);
        }

        /// <summary>True when any list holds a .cs path (a script change reloads the code).</summary>
        public bool HasScript => HasScriptIn(Imported) || HasScriptIn(Deleted) || HasScriptIn(MovedFrom) || HasScriptIn(MovedTo);

        private static string[] Copy(string[]? source)
        {
            return source == null ? Array.Empty<string>() : (string[])source.Clone();
        }

        private static bool HasScriptIn(string[] paths)
        {
            foreach (string path in paths)
            {
                if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
