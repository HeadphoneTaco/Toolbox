#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Builds the grouped tree for a searchable pop-up from '/' separated label paths.</summary>
    internal static class PopupTreeBuilder
    {
        /// <summary>The built tree plus any labels that were left out.</summary>
        internal sealed class Result
        {
            public List<PopupTreeNode> Roots { get; } = new List<PopupTreeNode>();

            /// <summary>Indexes of labels dropped because an earlier label had the same path.</summary>
            public List<int> Duplicates { get; } = new List<int>();

            /// <summary>Leaf nodes in label order.</summary>
            public List<PopupTreeNode> Leaves { get; } = new List<PopupTreeNode>();
        }

        public static Result Build(IReadOnlyList<GUIContent> labels)
        {
            Result result = new Result();
            Dictionary<string, PopupTreeNode> groups = new Dictionary<string, PopupTreeNode>(StringComparer.Ordinal);
            HashSet<string> leafPaths = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < labels.Count; i++)
            {
                string? text = labels[i]?.text;
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                string[] segments = Segments(text!);
                if (segments.Length == 0)
                {
                    continue;
                }

                string leafPath = string.Join("/", segments);
                if (!leafPaths.Add(leafPath))
                {
                    result.Duplicates.Add(i);
                    continue;
                }

                PopupTreeNode? parent = null;
                string path = string.Empty;
                for (int s = 0; s < segments.Length - 1; s++)
                {
                    path = s == 0 ? segments[s] : path + "/" + segments[s];
                    if (!groups.TryGetValue(path, out PopupTreeNode? group))
                    {
                        group = new PopupTreeNode(segments[s], path, -1, null);
                        groups.Add(path, group);
                        Attach(result, parent, group);
                    }

                    parent = group;
                }

                PopupTreeNode leaf = new PopupTreeNode(segments[segments.Length - 1], leafPath, i, labels[i]);
                Attach(result, parent, leaf);
                result.Leaves.Add(leaf);
            }

            return result;
        }

        /// <summary>Splits a label into path segments, ignoring empty ones ("A//B" and a trailing "/").</summary>
        internal static string[] Segments(string text)
        {
            string[] raw = text.Split('/');
            List<string> kept = new List<string>(raw.Length);
            foreach (string part in raw)
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0)
                {
                    kept.Add(trimmed);
                }
            }

            return kept.ToArray();
        }

        private static void Attach(Result result, PopupTreeNode? parent, PopupTreeNode node)
        {
            if (parent == null)
            {
                result.Roots.Add(node);
            }
            else
            {
                parent.Add(node);
            }
        }
    }
}
