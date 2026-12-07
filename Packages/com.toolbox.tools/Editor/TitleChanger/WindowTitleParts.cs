#nullable enable
using System;
using System.Text.RegularExpressions;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>
    /// Splits the window text Unity wrote into the part before our title (the "Administrator: " prefix when Unity runs
    /// elevated, in Unity's own language) and the trailing graphics API tag, and puts a wanted window text together.
    /// Unity adds both after the title hook returns, so they are read from the real window text, not hard-coded.
    /// Pure functions so tests need no window.
    /// </summary>
    internal static class WindowTitleParts
    {
        // Unity's tag is a space and then "<API>" at the very end, such as " <DX12>".
        private static readonly Regex TrailingTag = new Regex(@" <[^<>]*>$", RegexOptions.CultureInvariant);

        /// <summary>
        /// Finds our title inside the window text. Prefix is everything before it, tag is everything after it.
        /// With an empty title there is nothing to find, so the tag is the trailing " &lt;...&gt;" and the prefix the rest.
        /// Returns false when the text does not contain our title, so nothing can be learned from it.
        /// </summary>
        public static bool TrySplit(string windowText, string title, out string prefix, out string tag)
        {
            if (title.Length == 0)
            {
                Match match = TrailingTag.Match(windowText);
                tag = match.Success ? match.Value : string.Empty;
                prefix = match.Success ? windowText.Substring(0, match.Index) : windowText;
                return true;
            }

            int at = windowText.IndexOf(title, StringComparison.Ordinal);
            if (at < 0)
            {
                prefix = string.Empty;
                tag = string.Empty;
                return false;
            }

            prefix = windowText.Substring(0, at);
            tag = windowText.Substring(at + title.Length);
            return true;
        }

        /// <summary>The wanted window text: the prefix if wanted, then our title, then the tag if wanted.</summary>
        public static string Assemble(string prefix, string title, string tag, bool includePrefix, bool includeTag)
        {
            return (includePrefix ? prefix : string.Empty) + title + (includeTag ? tag : string.Empty);
        }
    }
}
