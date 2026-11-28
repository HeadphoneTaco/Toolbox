#nullable enable
using System;
using System.Collections.Generic;

namespace Toolbox.Core.Editor
{
    /// <summary>Rules for the optional "create new item" entry of the searchable pop-up.</summary>
    internal static class CreateItemRules
    {
        /// <summary>Checks a typed name; returns the trimmed name to create, or null with the reason in <paramref name="problem"/>.</summary>
        public static string? Validate(string? typed, IEnumerable<string> existingPaths, out string problem)
        {
            string name = (typed ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                problem = "Type a name first.";
                return null;
            }

            foreach (string existing in existingPaths)
            {
                if (string.Equals(existing?.Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    problem = "\"" + name + "\" already exists.";
                    return null;
                }
            }

            problem = string.Empty;
            return name;
        }
    }
}
