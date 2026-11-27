#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>File and folder path helpers.</summary>
    public static class FileUtils
    {
        /// <summary>Writes the text to the path, creating any missing folders first.</summary>
        public static void WriteAllText(string path, string contents)
        {
            CreateFoldersFor(path);
            File.WriteAllText(path, contents);
        }

        /// <summary>Creates the folders that contain <paramref name="path"/> when they do not exist yet.</summary>
        public static void CreateFoldersFor(string? path)
        {
            if (path.IsNullOrEmpty())
            {
                Debug.LogWarning("Can't make a directory for an empty path.");
                return;
            }

            string? folder = Path.GetDirectoryName(path);

            if (folder.IsNullOrEmpty() || Directory.Exists(folder))
            {
                return;
            }

            Directory.CreateDirectory(folder);
        }

        /// <summary>Converts backslashes to forward slashes.</summary>
        public static string CleanPath(string path)
        {
            return path.Replace('\\', '/');
        }

        /// <summary>
        /// Gets files matching a list of search patterns separated by commas or semicolons (for example
        /// <c>"*.png; *.jpg"</c>). A null pattern, <c>*</c> or anything containing <c>*.*</c> returns every file.
        /// Duplicates (compared by full path, ignoring case) are removed.
        /// </summary>
        public static IEnumerable<FileInfo> GetFilesByExtensions(this DirectoryInfo dir, string? searchPatterns, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            if (searchPatterns == null || searchPatterns.Contains("*.*") || searchPatterns == "*")
            {
                return dir.EnumerateFiles("*", searchOption);
            }

            // CoreUtils used capturing groups here, and Regex.Split adds captured text to the result as extra patterns.
            string[] searchList = searchPatterns.SplitRegex(@"\s*[,;]\s*");

            return searchList.SelectMany(s => dir.GetFiles(s, searchOption)).Distinct(new FileInfoComparer());
        }

        private class FileInfoComparer : IEqualityComparer<FileInfo>
        {
            public bool Equals(FileInfo? x, FileInfo? y)
            {
                return (x == null && y == null) || (x != null && y != null && x.FullName.Equals(y.FullName, StringComparison.OrdinalIgnoreCase));
            }

            public int GetHashCode(FileInfo file)
            {
                return file.FullName.GetHashCode();
            }
        }
    }
}
