#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>The values a resave run uses. Plain data so tests can build it without the settings asset.</summary>
    public sealed class ResaveOptions
    {
        public ResaveOptions(IEnumerable<string> skippedExtensions, IEnumerable<string> ignoredNamespaces, int groupSize)
        {
            SkippedExtensions = new HashSet<string>(skippedExtensions.Select(Normalise), StringComparer.OrdinalIgnoreCase);
            IgnoredNamespaces = new HashSet<string>(ignoredNamespaces);
            GroupSize = Math.Max(1, groupSize);
        }

        public HashSet<string> SkippedExtensions { get; }
        public HashSet<string> IgnoredNamespaces { get; }
        public int GroupSize { get; }

        /// <summary>The defaults the CoreUtils resaver used.</summary>
        public static ResaveOptions Defaults()
        {
            return new ResaveOptions(ResaveSettings.DefaultSkippedExtensions, ResaveSettings.DefaultIgnoredNamespaces, ResaveSettings.DefaultGroupSize);
        }

        private static string Normalise(string extension)
        {
            string trimmed = extension.Trim();
            return trimmed.Length > 0 && trimmed[0] != '.' ? "." + trimmed : trimmed;
        }
    }
}
