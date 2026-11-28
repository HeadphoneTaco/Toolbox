#nullable enable
using System;
using System.Text.RegularExpressions;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>One ordered search and replace step. Matching ignores case.</summary>
    [Serializable]
    public class DragnetRule
    {
        private static readonly TimeSpan _matchTimeout = TimeSpan.FromSeconds(2);

        public string Name = "";
        public string SearchPattern = "";
        public string ReplacePattern = "";

        /// <summary>When set, the rule only runs on paths an earlier rule already changed (never on the first rule).</summary>
        public bool OnlySearchChanges;

        public bool ShowDetails = true;

        [NonSerialized] private Regex? _regex;
        [NonSerialized] private string? _compiledFor;
        [NonSerialized] private string? _error;

        /// <summary>The reason the search pattern cannot be used, or null when it is fine.</summary>
        public string? Error
        {
            get
            {
                Compile();
                return _error;
            }
        }

        public bool IsValid => Error == null;

        /// <summary>Applies the rule. Returns an empty string when the rule is unusable, so callers keep the old path.</summary>
        public string Convert(string path)
        {
            Compile();
            if (_regex == null)
            {
                return "";
            }

            try
            {
                return _regex.Replace(path, ReplacePattern ?? "");
            }
            catch (RegexMatchTimeoutException)
            {
                _error = "The search pattern took too long to match.";
                return "";
            }
        }

        public bool IsMatch(string path)
        {
            Compile();
            if (_regex == null)
            {
                return false;
            }

            try
            {
                return _regex.IsMatch(path);
            }
            catch (RegexMatchTimeoutException)
            {
                _error = "The search pattern took too long to match.";
                return false;
            }
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(Name) ? SearchPattern + " > " + ReplacePattern : Name;
        }

        // Compiles again whenever the pattern text differs from what was compiled, so undo and direct field edits are never stale.
        private void Compile()
        {
            string pattern = SearchPattern ?? "";
            if (_compiledFor == pattern && (_regex != null || _error != null))
            {
                return;
            }

            _compiledFor = pattern;
            _regex = null;
            _error = null;

            if (pattern.Length == 0)
            {
                _error = "No search pattern defined.";
                return;
            }

            try
            {
                _regex = new Regex(pattern, RegexOptions.IgnoreCase, _matchTimeout);
            }
            catch (ArgumentException e)
            {
                _error = e.Message;
            }
        }
    }
}
