#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>Finds components whose script is missing, in loaded scenes or in prefab assets. No window needed.</summary>
    public static class MissingScriptFinder
    {
        /// <summary>The progress callback is only called when more than this many roots are searched.</summary>
        public const int ProgressThreshold = 300;

        /// <summary>Searches every root of every loaded scene.</summary>
        public static MissingScriptReport FindInScenes(Func<int, int, string, bool>? progress = null)
        {
            return Find(UnityUtils.GetRootObjects().Select(r => (r, (string?)null)).ToList(), progress);
        }

        /// <summary>Searches every prefab asset in the project.</summary>
        public static MissingScriptReport FindInPrefabs(Func<int, int, string, bool>? progress = null)
        {
            string[] paths = AssetDatabase.FindAssets("t:Prefab").Select(AssetDatabase.GUIDToAssetPath).ToArray();
            return FindInPrefabs(paths, progress);
        }

        /// <summary>Searches the prefab assets at <paramref name="paths"/>. Paths that load no GameObject are skipped.</summary>
        public static MissingScriptReport FindInPrefabs(IEnumerable<string> paths, Func<int, int, string, bool>? progress = null)
        {
            List<(GameObject, string?)> roots = new List<(GameObject, string?)>();
            foreach (string path in paths)
            {
                GameObject? prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                {
                    roots.Add((prefab, path));
                }
            }

            return Find(roots, progress);
        }

        /// <summary>Searches the given roots (and everything below them). Destroyed roots are skipped.</summary>
        public static MissingScriptReport FindInObjects(IEnumerable<GameObject> roots)
        {
            return Find(roots.Select(r => (r, (string?)null)).ToList(), null);
        }

        private static MissingScriptReport Find(List<(GameObject Root, string? Path)> roots, Func<int, int, string, bool>? progress)
        {
            MissingScriptReport report = new MissingScriptReport();
            for (int i = 0; i < roots.Count; i++)
            {
                GameObject root = roots[i].Root;
                if (root == null)
                {
                    continue;
                }

                MissingScriptRoot info = new MissingScriptRoot(root, roots[i].Path);
                report.SearchTotal += Search(root, root, info);
                report.MissingTotal += info.Entries.Count;
                if (info.Entries.Count > 0)
                {
                    report.Roots.Add(info);
                }

                if (progress != null && roots.Count > ProgressThreshold && progress(i, roots.Count, root.name))
                {
                    report.Cancelled = true;
                    break;
                }
            }

            return report;
        }

        private static int Search(GameObject go, GameObject root, MissingScriptRoot info)
        {
            int searched = 1;
            Component[] components = go.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null)
                {
                    info.Entries.Add(new MissingScriptEntry(go, i, DisplayPath(go, root, i)));
                }
            }

            Transform transform = go.transform;
            for (int i = 0; i < transform.childCount; i++)
            {
                searched += Search(transform.GetChild(i).gameObject, root, info);
            }

            return searched;
        }

        /// <summary>
        /// Root name, the names from below the root down to <paramref name="go"/>, then the one based slot. Built by walking
        /// the parents, so a child that shares the root's name is shown correctly (CoreUtils replaced the root's name inside
        /// the full path as text, which cut the child's name too).
        /// </summary>
        public static string DisplayPath(GameObject go, GameObject root, int componentIndex)
        {
            StringBuilder path = new StringBuilder();
            Transform? current = go.transform;
            Transform rootTransform = root.transform;
            while (current != null && current != rootTransform)
            {
                path.Insert(0, "/" + current.name);
                current = current.parent;
            }

            return $"{root.name}{path} #{componentIndex + 1}";
        }
    }
}
