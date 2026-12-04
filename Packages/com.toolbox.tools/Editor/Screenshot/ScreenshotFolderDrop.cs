#nullable enable
using System;

namespace Toolbox.Tools.Editor
{
    /// <summary>Turns the paths of a drag onto the Save Folder field into the field's value.</summary>
    public static class ScreenshotFolderDrop
    {
        /// <summary>
        /// Returns the folder path to put in the field, or null when the drop is refused.
        /// A drop is accepted only when it holds exactly one path and that path is a folder.
        /// Project window folders keep their "Assets/..." form; File Explorer folders give a full path.
        /// Backslashes become forward slashes, like the Browse button gives.
        /// </summary>
        /// <param name="paths">The dragged paths, as in DragAndDrop.paths. May be null.</param>
        /// <param name="folderExists">Tells whether a path is an existing folder.</param>
        public static string? Resolve(string[]? paths, Func<string, bool> folderExists)
        {
            if (paths == null || paths.Length != 1 || string.IsNullOrWhiteSpace(paths[0]))
            {
                return null;
            }

            string path = paths[0].Trim().Replace('\\', '/');
            if (path.Length > 1 && path.EndsWith("/", StringComparison.Ordinal) && !path.EndsWith(":/", StringComparison.Ordinal))
            {
                path = path.TrimEnd('/');
            }

            return folderExists(path) ? path : null;
        }
    }
}
