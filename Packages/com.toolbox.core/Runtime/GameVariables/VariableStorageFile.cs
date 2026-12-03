#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// The save file logic behind <see cref="Storage"/>: where the file lives, how variables become JSON, and how
    /// saved entries are matched back to variables by name (never by list position).
    /// </summary>
    internal static class VariableStorageFile
    {
        [Serializable]
        internal class StorageData
        {
            public VariableData[] variables = Array.Empty<VariableData>();
        }

        [Serializable]
        internal class VariableData
        {
            public string name = "";
            public string value = "";
        }

        /// <summary>The full path of the save file under <see cref="Application.persistentDataPath"/>, or null for an unusable name.</summary>
        internal static string? GetPath(string fileName, string? root = null)
        {
            string clean = FileUtils.CleanPath((fileName ?? "").Trim()).Trim('/');
            if (clean.Length == 0 || Path.IsPathRooted(clean) || Array.IndexOf(clean.Split('/'), "..") >= 0)
            {
                return null;
            }

            return $"{root ?? Application.persistentDataPath}/{clean}.json";
        }

        /// <summary>Names used by more than one non-null variable. Those variables cannot be told apart, so they are neither saved nor loaded.</summary>
        internal static HashSet<string> FindDuplicateNames(IReadOnlyList<BaseGameVariable?> variables)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> duplicates = new HashSet<string>(StringComparer.Ordinal);
            foreach (BaseGameVariable? variable in variables)
            {
                if (variable != null && !seen.Add(variable.Name))
                {
                    duplicates.Add(variable.Name);
                }
            }

            return duplicates;
        }

        /// <summary>Builds the JSON for every non-null variable with a unique name. Duplicate names are logged as errors.</summary>
        internal static string ToJson(IReadOnlyList<BaseGameVariable?> variables, UnityEngine.Object? context = null)
        {
            HashSet<string> duplicates = FindDuplicateNames(variables);
            foreach (string duplicate in duplicates)
            {
                Debug.LogError($"Storage: more than one variable is named '{duplicate}', so none of them is saved. Give each saved variable a unique name.", context);
            }

            List<VariableData> entries = new List<VariableData>();
            foreach (BaseGameVariable? variable in variables)
            {
                if (variable == null || duplicates.Contains(variable.Name))
                {
                    continue;
                }

                entries.Add(new VariableData { name = variable.Name, value = variable.ValueString });
            }

            return JsonUtility.ToJson(new StorageData { variables = entries.ToArray() }, true);
        }

        /// <summary>
        /// Sets each variable from the saved entry with the same name. Saved entries with no variable, and variables
        /// with no entry, are ignored. Bad text logs a warning naming the variable and loading carries on.
        /// Returns false when the text is not a usable save file.
        /// </summary>
        internal static bool Apply(string json, IReadOnlyList<BaseGameVariable?> variables, UnityEngine.Object? context = null)
        {
            StorageData? data;
            try
            {
                data = JsonUtility.FromJson<StorageData>(json);
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning($"Storage: saved data found but not loaded ({e.Message}).", context);
                return false;
            }

            if (data == null || data.variables == null)
            {
                Debug.LogWarning("Storage: saved data found but not loaded. Format change?", context);
                return false;
            }

            HashSet<string> duplicates = FindDuplicateNames(variables);
            foreach (string duplicate in duplicates)
            {
                Debug.LogError($"Storage: more than one variable is named '{duplicate}', so none of them is loaded. Give each saved variable a unique name.", context);
            }

            Dictionary<string, VariableData> saved = new Dictionary<string, VariableData>(StringComparer.Ordinal);
            HashSet<string> ambiguousSaved = new HashSet<string>(StringComparer.Ordinal);
            foreach (VariableData? entry in data.variables)
            {
                if (entry == null || entry.name == null)
                {
                    continue;
                }

                if (!saved.TryAdd(entry.name, entry))
                {
                    ambiguousSaved.Add(entry.name);
                }
            }

            foreach (BaseGameVariable? variable in variables)
            {
                if (variable == null || duplicates.Contains(variable.Name) || !saved.TryGetValue(variable.Name, out VariableData? entry))
                {
                    continue;
                }

                if (ambiguousSaved.Contains(variable.Name))
                {
                    Debug.LogWarning($"Storage: the save file has '{variable.Name}' more than once, so it was not loaded.", context);
                    continue;
                }

                TrySetFromText(variable, entry.value, context);
            }

            return true;
        }

        /// <summary>Sets the variable from text. Bad or unsupported text logs a warning naming the variable and returns false.</summary>
        internal static bool TrySetFromText(BaseGameVariable variable, string? text, UnityEngine.Object? context = null)
        {
            try
            {
                variable.ValueString = text ?? "";
                return true;
            }
            catch (Exception e) when (e is FormatException || e is NotSupportedException)
            {
                Debug.LogWarning($"Could not load a saved value for '{variable.Name}': {e.Message}", context != null ? context : variable);
                return false;
            }
        }
    }
}
