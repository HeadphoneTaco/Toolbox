#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Toolbox.Core
{
    /// <summary>String helpers: case-insensitive search and replace, regex conveniences and name formatting.</summary>
    public static class StringUtils
    {
        /// <summary>
        /// Returns true if <paramref name="text"/> contains <paramref name="search"/> using the given comparison.
        /// An empty or null search string is always found.
        /// </summary>
        public static bool ContainsSafe(this string? text, string? search, StringComparison comparisonType)
        {
            if (search.IsNullOrEmpty())
            {
                return true;
            }

            if (text.IsNullOrEmpty())
            {
                return false;
            }

            return text.IndexOf(search, comparisonType) >= 0;
        }

        /// <summary>
        /// Obsolete forward to <see cref="ContainsSafe"/>. Kept because on a string, text.Contains(...) binds to .NET's built-in method, which throws on a null text.
        /// </summary>
        [Obsolete("Use StringUtils.ContainsSafe. On a string, text.Contains(...) runs .NET's built-in method, which throws on a null text.")]
        public static bool Contains(this string? text, string? search, StringComparison comparisonType)
        {
            return text.ContainsSafe(search, comparisonType);
        }

        /// <summary>Returns true if the string is null or empty.</summary>
        public static bool IsNullOrEmpty([NotNullWhen(false)] this string? source)
        {
            return string.IsNullOrEmpty(source);
        }

        /// <summary>Splits on a string separator, dropping empty entries.</summary>
        public static string[] SplitNonEmpty(this string str, string sep)
        {
            return str.Split(new[] { sep }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>
        /// Obsolete forward to <see cref="SplitNonEmpty"/>. Kept because text.Split(...) binds to .NET's built-in method, which keeps empty entries.
        /// </summary>
        [Obsolete("Use StringUtils.SplitNonEmpty. text.Split(...) runs .NET's built-in method, which keeps empty entries.")]
        public static string[] Split(this string str, string sep)
        {
            return str.SplitNonEmpty(sep);
        }

        public static string AggregateToString<T>(this IEnumerable<T> ie, Func<T, string> converter, string prepend = "", string append = "")
        {
            return AggregateToString(ie, ", ", converter, prepend, append);
        }

        /// <summary>Joins the items, converted with <paramref name="converter"/> (ToString by default), using the separator.</summary>
        public static string AggregateToString<T>(this IEnumerable<T> strings, string sep = ", ", Func<T, string>? converter = null, string prepend = "", string append = "")
        {
            converter ??= v => v?.ToString() ?? string.Empty;

            StringBuilder builder = new StringBuilder(prepend);
            foreach (T item in strings)
            {
                if (builder.Length > prepend.Length)
                {
                    builder.Append(sep);
                }

                builder.Append(converter(item));
            }

            return builder.Append(append).ToString();
        }

        /// <summary>A convenience extension version of <see cref="Regex.IsMatch(string, string, RegexOptions)"/>.</summary>
        public static bool ContainsRegex(this string input, string pattern, RegexOptions options = RegexOptions.None)
        {
            return Regex.Match(input, pattern, options).Success;
        }

        /// <summary>A convenience extension version of <see cref="Regex.Replace(string, string, string, RegexOptions)"/>.</summary>
        public static string ReplaceRegex(this string input, string pattern, string replacement, RegexOptions options = RegexOptions.None)
        {
            return Regex.Replace(input, pattern, replacement, options);
        }

        /// <summary>A convenience extension version of <see cref="Regex.Split(string, string, RegexOptions)"/>.</summary>
        public static string[] SplitRegex(this string input, string pattern, RegexOptions options = RegexOptions.None)
        {
            return Regex.Split(input, pattern, options);
        }

        /// <summary>Replaces every occurrence of <paramref name="oldValue"/> using the given comparison type.</summary>
        public static string ReplaceAll(this string originalString, string oldValue, string newValue, StringComparison comparisonType)
        {
            int startIndex = 0;
            while (true)
            {
                startIndex = originalString.IndexOf(oldValue, startIndex, comparisonType);
                if (startIndex == -1)
                {
                    break;
                }

                originalString = originalString.Substring(0, startIndex) + newValue + originalString.Substring(startIndex + oldValue.Length);
                startIndex += newValue.Length;
            }

            return originalString;
        }

        /// <summary>
        /// Obsolete forward to <see cref="ReplaceAll"/>. Kept because text.Replace(...) binds to .NET's built-in method.
        /// </summary>
        [Obsolete("Use StringUtils.ReplaceAll. text.Replace(...) runs .NET's built-in method.")]
        public static string Replace(this string originalString, string oldValue, string newValue, StringComparison comparisonType)
        {
            return originalString.ReplaceAll(oldValue, newValue, comparisonType);
        }

        /// <summary>Parses a file name or camel case ID into a readable name.</summary>
        /// <param name="text">The text to convert.</param>
        /// <param name="capitalize">If true, capitalizes the first character of each word.</param>
        /// <param name="removeNumbers">If true, removes numbers.</param>
        /// <param name="removeSingleLetters">If true, removes individual letters.</param>
        public static string ToSpacedName(this string text, bool capitalize = true, bool removeNumbers = true, bool removeSingleLetters = true)
        {
            text = text.ReplaceRegex(@"[A-Z][a-z]", " $0").ReplaceRegex(@"([0-9])([A-Za-z])|([A-Za-z])([0-9])", "$1$3 $2$4");

            text = RemoveSymbols(text, removeSingleLetters);

            if (removeNumbers)
            {
                text = RemoveNumbers(text, removeSingleLetters);
            }
            else if (removeSingleLetters)
            {
                text = RemoveSingleLetters(text);
            }

            return capitalize ? text.ToCapitalized().Trim() : text.Trim();
        }

        private static string RemoveSymbols(string text, bool removeSingleLetters)
        {
            string[] parts = text.Split(new[] { ' ', '\t', '.', '_', '-', '#', '$', '%' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length <= 1 && removeSingleLetters)
                {
                    continue;
                }

                if (sb.Length != 0)
                {
                    sb.Append(" ");
                }

                sb.Append(parts[i]);
            }

            return sb.ToString();
        }

        private static string RemoveNumbers(string text, bool removeSingleLetters)
        {
            string[] parts = text.Split(new[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length <= 1 && removeSingleLetters)
                {
                    continue;
                }

                if (sb.Length != 0)
                {
                    sb.Append(" ");
                }

                sb.Append(parts[i].Trim());
            }

            return sb.ToString();
        }

        private static string RemoveSingleLetters(string text)
        {
            string[] parts = text.Split(new[] { ' ', '\t', '.', '_', '-', '#', '$', '%' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 1 && !char.IsDigit(parts[i][0]))
                {
                    continue;
                }

                if (sb.Length != 0)
                {
                    sb.Append(" ");
                }

                sb.Append(parts[i]);
            }

            return sb.ToString();
        }

        /// <summary>Capitalizes the first letter of each word.</summary>
        /// <param name="text">The text to capitalize.</param>
        /// <param name="invariant">If true, capitalizes the same way regardless of the current culture.</param>
        public static string ToCapitalized(this string text, bool invariant = false)
        {
            return invariant ? CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text) : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text);
        }

        /// <summary>Capitalizes the first letter of each word except words normally lower case in titles ("of", "the", ...).</summary>
        public static string ToTitleCase(this string text)
        {
            foreach (Match match in Regex.Matches(text, @"\w+", RegexOptions.IgnoreCase))
            {
                string prefix = text.Substring(0, match.Index);
                string change = Regex.IsMatch(match.Value, @"\b(a|an|the|at|by|for|in|of|on|to|up|and|as|but|it|or|nor|with)\b", RegexOptions.IgnoreCase) ? match.Value.ToLower() : match.Value.ToCapitalized();
                string postFix = text.Substring(match.Index + match.Length);

                text = prefix + change + postFix;
            }

            return text;
        }

        /// <summary>"FooBar baz" becomes "foo_bar_baz".</summary>
        public static string ToUnderscored(this string text)
        {
            return Regex.Replace(text, @"(?:(?<!\b)([A-Z])|\s+)", m => "_" + m.Groups[1].Value.ToLower(), RegexOptions.Singleline).ToLower();
        }

        /// <summary>"FooBar baz" becomes "foo-bar-baz".</summary>
        public static string ToKebab(this string text)
        {
            return Regex.Replace(text, @"(?:(?<!\b)([A-Z])|\s+)", m => "-" + m.Groups[1].Value.ToLower(), RegexOptions.Singleline).ToLower();
        }

        /// <summary>"fooBar2" becomes "Foo Bar 2".</summary>
        public static string FromCamel(this string text)
        {
            return Regex.Replace(text, "(?<=[a-z])([A-Z0-9])", " $1").ToCapitalized(true);
        }

        /// <summary>Converts words separated by symbols or spaces to camel case ("foo bar" becomes "FooBar", or "fooBar" with <paramref name="firstLower"/>).</summary>
        public static string ToCamel(this string text, bool firstLower = false)
        {
            text = text.Trim();
            if (text.Length == 0)
            {
                return "";
            }

            if (text.Length == 1)
            {
                return text.ToLowerInvariant();
            }

            string camel = Regex.Replace(text, "[\\W_]+", " ", RegexOptions.Singleline);
            camel = Regex.Replace(camel, "(.)([A-Z][a-z])", "$1 $2");
            camel = camel.ToCapitalized(true).Replace(" ", "");
            if (camel.Length == 0)
            {
                return "";
            }

            if (camel.Length == 1)
            {
                return camel.ToLowerInvariant();
            }

            if (firstLower)
            {
                return camel.Substring(0, 1).ToLowerInvariant() + camel.Substring(1);
            }

            return camel;
        }
    }
}
