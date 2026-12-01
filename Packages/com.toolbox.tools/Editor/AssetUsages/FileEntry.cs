#nullable enable
using System;
using System.IO;
using System.Text.RegularExpressions;
using SQLite4Unity3d;
using UnityEditor;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>One asset file in the reference database. Derived from CoreUtils (MIT, see Third Party Notices.md).</summary>
    public class FileEntry
    {
        private string? _displayPath;

        [PrimaryKey]
        public Guid Guid { get; set; }

        public string Path { get; set; } = string.Empty;

        /// <summary>The path without everything up to and including "Assets/".</summary>
        public string DisplayPath => _displayPath ??= Regex.Replace(Path, "^.*Assets/", string.Empty, RegexOptions.IgnoreCase);

        public bool Exists => File.Exists(Path);

        public string GuidString => Guid.ToString("N");

        /// <summary>Needed by the database when it builds rows.</summary>
        public FileEntry()
        {
        }

        public FileEntry(Guid guid, string path)
        {
            Guid = guid;
            Path = path;
        }

        public FileEntry(Guid guid)
        {
            Guid = guid;
            Path = AssetDatabase.GUIDToAssetPath(guid.ToString("N"));
        }

        public override string ToString()
        {
            return $"[File: Guid={Guid}, Path={Path}]";
        }
    }
}
