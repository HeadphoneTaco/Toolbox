#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Plain logic for Delete Empty Folders: finds empty folders under a root and deletes them deepest first.
    /// A folder is empty when it holds no files except .meta files of empty subfolders, and every subfolder is empty.
    /// The root itself is never reported, and nothing outside the root is read or deleted.
    /// </summary>
    public static class EmptyFolderScanner
    {
        public const string MetaExtension = ".meta";

        /// <summary>Returns the empty folders under <paramref name="root"/> (forward slashes), deepest first.</summary>
        public static List<string> FindEmptyFolders(string root)
        {
            string normalizedRoot = Normalize(root);
            List<string> found = new List<string>();
            if (!Directory.Exists(normalizedRoot))
            {
                return found;
            }

            foreach (string child in SortedDirectories(normalizedRoot))
            {
                if (IsHiddenFolderName(Path.GetFileName(child)))
                {
                    continue;
                }

                Collect(child, found);
            }

            found.Sort(CompareDeepestFirst);
            return found;
        }

        /// <summary>
        /// Deletes every empty folder under <paramref name="root"/>, deepest first, using <paramref name="delete"/>.
        /// A delete that returns false is reported in Failed and its parents are kept.
        /// </summary>
        public static EmptyFolderResult DeleteEmptyFolders(string root, Func<string, bool> delete, Func<int, int, string, bool>? shouldCancel = null)
        {
            if (delete == null)
            {
                throw new ArgumentNullException(nameof(delete));
            }

            EmptyFolderResult result = new EmptyFolderResult();
            List<string> folders = FindEmptyFolders(root);
            for (int i = 0; i < folders.Count; i++)
            {
                string folder = folders[i];
                if (shouldCancel != null && shouldCancel(i, folders.Count, folder))
                {
                    result.Cancelled = true;
                    break;
                }

                if (!Directory.Exists(folder))
                {
                    continue;
                }

                // A parent whose child failed to delete is no longer empty on disk.
                if (Directory.GetDirectories(folder).Length > 0)
                {
                    result.Failed.Add(folder);
                    continue;
                }

                if (delete(folder))
                {
                    result.Deleted.Add(folder);
                }
                else
                {
                    result.Failed.Add(folder);
                }
            }

            return result;
        }

        /// <summary>True for folders Unity ignores (name starts with '.' or ends with '~'); these are never treated as empty.</summary>
        public static bool IsHiddenFolderName(string name)
        {
            return name.StartsWith(".", StringComparison.Ordinal) || name.EndsWith("~", StringComparison.Ordinal);
        }

        public static int CompareDeepestFirst(string a, string b)
        {
            int result = Depth(b).CompareTo(Depth(a));
            return result != 0 ? result : string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }

        private static bool Collect(string folder, List<string> found)
        {
            bool empty = true;
            HashSet<string> emptyChildMetaNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string child in SortedDirectories(folder))
            {
                string name = Path.GetFileName(child);
                if (IsHiddenFolderName(name))
                {
                    empty = false;
                    continue;
                }

                if (Collect(child, found))
                {
                    emptyChildMetaNames.Add(name + MetaExtension);
                }
                else
                {
                    empty = false;
                }
            }

            foreach (string file in Directory.GetFiles(folder))
            {
                if (!emptyChildMetaNames.Contains(Path.GetFileName(file)))
                {
                    empty = false;
                }
            }

            if (empty)
            {
                found.Add(folder);
            }

            return empty;
        }

        private static List<string> SortedDirectories(string folder)
        {
            List<string> dirs = new List<string>();
            foreach (string dir in Directory.GetDirectories(folder))
            {
                dirs.Add(Normalize(dir));
            }

            dirs.Sort(StringComparer.OrdinalIgnoreCase);
            return dirs;
        }

        private static int Depth(string path)
        {
            int depth = 0;
            foreach (char c in path)
            {
                if (c == '/')
                {
                    depth++;
                }
            }

            return depth;
        }

        private static string Normalize(string path)
        {
            return path.Replace('\\', '/').TrimEnd('/');
        }
    }

    public class EmptyFolderResult
    {
        public List<string> Deleted { get; } = new List<string>();
        public List<string> Failed { get; } = new List<string>();
        public bool Cancelled { get; set; }
    }
}
