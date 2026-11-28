#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>The window-free logic: filtering paths, applying ordered rules, finding conflicts.</summary>
    public static class DragnetEngine
    {
        private static readonly TimeSpan _filterTimeout = TimeSpan.FromSeconds(2);

        /// <summary>Normalises a root folder to forward slashes with no trailing slash. A leading slash is kept.</summary>
        public static string NormalizeRoot(string? root)
        {
            return string.IsNullOrEmpty(root) ? "" : root.Replace('\\', '/').TrimEnd('/');
        }

        /// <summary>Keeps the paths that sit inside <paramref name="root"/> (a whole folder name, not a name prefix) and returns them relative to it.</summary>
        public static List<string> TrimRoot(IEnumerable<string> paths, string root)
        {
            string prefix = NormalizeRoot(root) + "/";
            List<string> result = new List<string>();
            foreach (string raw in paths)
            {
                string path = raw.Replace('\\', '/');
                if (path.Length > prefix.Length && path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(path.Substring(prefix.Length));
                }
            }

            return result;
        }

        /// <summary>
        /// Applies the include and exclude patterns (case-insensitive) and sorts the result.
        /// On an invalid pattern the result is empty and <paramref name="error"/> says why.
        /// </summary>
        public static List<string> FilterPaths(IEnumerable<string> paths, string? includePattern, string? excludePattern, out string? error)
        {
            error = null;
            Regex? include = null;
            Regex? exclude = null;
            try
            {
                if (!string.IsNullOrEmpty(includePattern))
                {
                    include = new Regex(includePattern, RegexOptions.IgnoreCase, _filterTimeout);
                }

                if (!string.IsNullOrEmpty(excludePattern))
                {
                    exclude = new Regex(excludePattern, RegexOptions.IgnoreCase, _filterTimeout);
                }
            }
            catch (ArgumentException e)
            {
                error = e.Message;
                return new List<string>();
            }

            List<string> result = new List<string>();
            try
            {
                foreach (string path in paths)
                {
                    if ((include == null || include.IsMatch(path)) && (exclude == null || !exclude.IsMatch(path)))
                    {
                        result.Add(path);
                    }
                }
            }
            catch (RegexMatchTimeoutException)
            {
                error = "An include or exclude pattern took too long to match.";
                return new List<string>();
            }

            result.Sort(StringComparer.OrdinalIgnoreCase);
            return result;
        }

        /// <summary>
        /// Runs the rules, in order, over each path. A path becomes a change when a rule that is not "only search changes"
        /// matches it and the final destination differs. Empty results of a rule are ignored (the path is kept).
        /// Targets that are used twice, or are not valid relative paths, are marked as conflicts.
        /// </summary>
        public static DragnetPlan BuildPlan(string rootPath, IEnumerable<string> paths, IList<DragnetRule> rules)
        {
            List<DragnetChange> changes = new List<DragnetChange>();
            List<List<DragnetChange>> byRule = new List<List<DragnetChange>>();
            List<string?> ruleErrors = new List<string?>();
            foreach (DragnetRule rule in rules)
            {
                byRule.Add(new List<DragnetChange>());
                ruleErrors.Add(rule.Error);
            }

            foreach (string path in paths)
            {
                if (!IsCandidate(path, rules))
                {
                    continue;
                }

                DragnetChange change = new DragnetChange(rootPath, path, rules.Count);
                ApplyRules(change, rules);
                if (change.DestinationPath == change.SourcePath)
                {
                    continue;
                }

                changes.Add(change);
                foreach (int ruleIndex in change.AppliedRules)
                {
                    byRule[ruleIndex].Add(change);
                }
            }

            MarkConflicts(changes);

            List<IReadOnlyList<DragnetChange>> readOnlyByRule = new List<IReadOnlyList<DragnetChange>>();
            foreach (List<DragnetChange> list in byRule)
            {
                readOnlyByRule.Add(list);
            }

            return new DragnetPlan(changes, readOnlyByRule, ruleErrors);
        }

        /// <summary>The reason a destination cannot be used, or null when it is a clean relative path.</summary>
        public static string? ValidateDestination(string destination)
        {
            if (destination.Length == 0)
            {
                return "The target path is empty.";
            }

            if (destination.StartsWith("/", StringComparison.Ordinal) || Path.IsPathRooted(destination) || destination.Contains(":"))
            {
                return "The target path must be relative to the root folder.";
            }

            char[] invalid = Path.GetInvalidFileNameChars();
            foreach (string segment in destination.Split('/'))
            {
                if (segment.Length == 0)
                {
                    return "The target path has an empty folder name.";
                }

                if (segment == "." || segment == "..")
                {
                    return "The target path leaves the root folder ('" + segment + "').";
                }

                if (segment.IndexOfAny(invalid) >= 0)
                {
                    return "The target path has characters a file name cannot have.";
                }
            }

            return null;
        }

        private static bool IsCandidate(string path, IList<DragnetRule> rules)
        {
            foreach (DragnetRule rule in rules)
            {
                if (!rule.OnlySearchChanges && rule.IsMatch(path))
                {
                    return true;
                }
            }

            return false;
        }

        private static void ApplyRules(DragnetChange change, IList<DragnetRule> rules)
        {
            string path = change.SourcePath;
            bool ruleFound = false;
            for (int i = 0; i < rules.Count; i++)
            {
                DragnetRule rule = rules[i];
                if (rule.OnlySearchChanges && !ruleFound && i != 0)
                {
                    change.SetPathAfterRule(i, path);
                    continue;
                }

                string newPath = rule.Convert(path);
                if (path != newPath && newPath.Length > 0)
                {
                    path = newPath;
                    ruleFound = true;
                    change.AddAppliedRule(i);
                }

                change.SetPathAfterRule(i, path);
            }

            change.DestinationPath = path;
        }

        private static void MarkConflicts(List<DragnetChange> changes)
        {
            Dictionary<string, DragnetChange> firstByTarget = new Dictionary<string, DragnetChange>(StringComparer.OrdinalIgnoreCase);
            foreach (DragnetChange change in changes)
            {
                string? invalid = ValidateDestination(change.DestinationPath);
                if (invalid != null)
                {
                    change.ConflictReason = invalid;
                    continue;
                }

                if (firstByTarget.TryGetValue(change.DestinationPath, out DragnetChange? first))
                {
                    change.ConflictReason = "'" + first.SourcePath + "' already moves to '" + change.DestinationPath + "'.";
                }
                else
                {
                    firstByTarget[change.DestinationPath] = change;
                }
            }
        }
    }
}
