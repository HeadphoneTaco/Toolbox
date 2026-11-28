#nullable enable
using System.Collections.Generic;
using System.Text;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>One file that will move from <see cref="SourcePath"/> to <see cref="DestinationPath"/> (both relative to <see cref="RootPath"/>).</summary>
    public class DragnetChange
    {
        private readonly string[] _pathAfterRule;
        private readonly List<int> _appliedRules = new List<int>();

        public DragnetChange(string rootPath, string sourcePath, int ruleCount)
        {
            RootPath = rootPath;
            SourcePath = sourcePath;
            DestinationPath = sourcePath;
            _pathAfterRule = new string[ruleCount];
            for (int i = 0; i < ruleCount; i++)
            {
                _pathAfterRule[i] = sourcePath;
            }
        }

        public string RootPath { get; }
        public string SourcePath { get; }
        public string DestinationPath { get; internal set; }

        /// <summary>Set when this change cannot be applied; it is then skipped by the move.</summary>
        public string? ConflictReason { get; internal set; }

        public bool HasConflict => ConflictReason != null;

        public string FullSourcePath => Combine(RootPath, SourcePath);
        public string FullDestinationPath => Combine(RootPath, DestinationPath);

        /// <summary>Indexes (into the rule list) of the rules that changed the path, in order.</summary>
        public IReadOnlyList<int> AppliedRules => _appliedRules;

        internal void SetPathAfterRule(int ruleIndex, string path)
        {
            _pathAfterRule[ruleIndex] = path;
        }

        internal void AddAppliedRule(int ruleIndex)
        {
            _appliedRules.Add(ruleIndex);
        }

        /// <summary>The path as it was going into the rule at <paramref name="ruleIndex"/>.</summary>
        public string GetPathBeforeRule(int ruleIndex)
        {
            return ruleIndex <= 0 ? SourcePath : _pathAfterRule[ruleIndex - 1];
        }

        /// <summary>The path as it was after the rule at <paramref name="ruleIndex"/> ran.</summary>
        public string GetPathAfterRule(int ruleIndex)
        {
            return _pathAfterRule[ruleIndex];
        }

        /// <summary>A multi-line description of how the destination was reached.</summary>
        public string GetInfo()
        {
            StringBuilder builder = new StringBuilder("Source Path:  " + SourcePath);
            foreach (int ruleIndex in _appliedRules)
            {
                builder.Append("\n Rule #").Append(ruleIndex + 1).Append(" --> ").Append(_pathAfterRule[ruleIndex]);
            }

            if (ConflictReason != null)
            {
                builder.Append("\n Conflict: ").Append(ConflictReason);
            }

            return builder.ToString();
        }

        private static string Combine(string root, string path)
        {
            return string.IsNullOrEmpty(root) ? path : root.TrimEnd('/') + "/" + path;
        }
    }
}
