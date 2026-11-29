#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>Works out which asset paths a resave run touches. No windows, no saving.</summary>
    public static class ResaveCollector
    {
        /// <summary>Every asset path in the project that passes <see cref="IsResavable"/>.</summary>
        public static List<string> CollectAll(ResaveOptions options)
        {
            return Filter(AssetDatabase.GetAllAssetPaths(), options);
        }

        /// <summary>
        /// The selected asset paths. A selected folder stands for every asset inside it. Paths that are not assets
        /// (scene objects give an empty path) are dropped.
        /// </summary>
        public static List<string> CollectSelection(IEnumerable<string> selectedPaths, ResaveOptions options)
        {
            List<string> expanded = new List<string>();
            foreach (string path in selectedPaths)
            {
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                if (AssetDatabase.IsValidFolder(path))
                {
                    foreach (string guid in AssetDatabase.FindAssets("", new[] { path }))
                    {
                        expanded.Add(AssetDatabase.GUIDToAssetPath(guid));
                    }
                }
                else
                {
                    expanded.Add(path);
                }
            }

            return Filter(expanded, options);
        }

        /// <summary>Removes duplicates, folders and paths that fail <see cref="IsResavable"/>. Keeps first-seen order.</summary>
        public static List<string> Filter(IEnumerable<string> paths, ResaveOptions options)
        {
            HashSet<string> seen = new HashSet<string>();
            List<string> result = new List<string>();
            foreach (string path in paths)
            {
                if (IsResavable(path, options) && !AssetDatabase.IsValidFolder(path) && seen.Add(path))
                {
                    result.Add(path);
                }
            }

            return result;
        }

        /// <summary>True for a path under Assets/ whose extension is not in the skipped list.</summary>
        public static bool IsResavable(string path, ResaveOptions options)
        {
            // Anything outside Assets/ is a package or a built-in resource, which cannot be resaved here.
            if (!path.StartsWith("Assets/", StringComparison.Ordinal))
            {
                return false;
            }

            return !options.SkippedExtensions.Contains(Path.GetExtension(path));
        }
    }
}
