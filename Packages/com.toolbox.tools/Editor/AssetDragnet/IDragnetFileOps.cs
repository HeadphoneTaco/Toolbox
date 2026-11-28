#nullable enable
using System;
using System.IO;
using System.Linq;
using UnityEditor;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>The file operations a move needs. One version goes through the AssetDatabase, one through System.IO.</summary>
    public interface IDragnetFileOps
    {
        bool FileExists(string path);

        bool FolderExists(string path);

        /// <summary>Creates the folder and any missing parents. Returns an error message, or null on success.</summary>
        string? CreateFolder(string path);

        /// <summary>Moves a file. Returns an error message, or null on success.</summary>
        string? Move(string source, string destination);

        bool FolderIsEmpty(string path);

        bool DeleteFolder(string path);
    }

    /// <summary>Plain files, moved with System.IO.</summary>
    public class SystemDragnetFileOps : IDragnetFileOps
    {
        public bool FileExists(string path)
        {
            return File.Exists(path);
        }

        public bool FolderExists(string path)
        {
            return Directory.Exists(path);
        }

        public string? CreateFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);
                return null;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public string? Move(string source, string destination)
        {
            try
            {
                File.Move(source, destination);
                return null;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public bool FolderIsEmpty(string path)
        {
            return Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any();
        }

        public bool DeleteFolder(string path)
        {
            try
            {
                Directory.Delete(path);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>Project assets. Everything goes through the AssetDatabase so GUIDs and references survive.</summary>
    public class AssetDatabaseDragnetFileOps : IDragnetFileOps
    {
        public bool FileExists(string path)
        {
            return File.Exists(path);
        }

        public bool FolderExists(string path)
        {
            return AssetDatabase.IsValidFolder(path);
        }

        public string? CreateFolder(string path)
        {
            string[] pieces = path.Split('/');
            string current = pieces[0];
            for (int i = 1; i < pieces.Length; i++)
            {
                string next = current + "/" + pieces[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    string guid = AssetDatabase.CreateFolder(current, pieces[i]);
                    if (string.IsNullOrEmpty(guid))
                    {
                        return "Could not create the folder '" + next + "'.";
                    }
                }

                current = next;
            }

            return null;
        }

        public string? Move(string source, string destination)
        {
            string error;
            string sourceFolder = Path.GetDirectoryName(source)!.Replace('\\', '/');
            string destinationFolder = Path.GetDirectoryName(destination)!.Replace('\\', '/');
            bool sameFolder = string.Equals(sourceFolder, destinationFolder, StringComparison.Ordinal);
            bool sameExtension = string.Equals(Path.GetExtension(source), Path.GetExtension(destination), StringComparison.Ordinal);

            if (sameFolder && sameExtension)
            {
                error = AssetDatabase.RenameAsset(source, Path.GetFileNameWithoutExtension(destination));
            }
            else
            {
                error = AssetDatabase.MoveAsset(source, destination);
            }

            return string.IsNullOrEmpty(error) ? null : error;
        }

        public bool FolderIsEmpty(string path)
        {
            return Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any();
        }

        public bool DeleteFolder(string path)
        {
            return AssetDatabase.DeleteAsset(path);
        }
    }
}
