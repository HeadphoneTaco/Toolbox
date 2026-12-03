#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SQLite4Unity3d;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// The SQLite file that remembers which asset file uses which. Knows nothing about the AssetDatabase, so it can be
    /// tested against a temporary file. Every value reaches SQLite as a bound parameter, never pasted into the SQL text.
    /// Derived from CoreUtils (MIT, see Third Party Notices.md).
    /// </summary>
    internal sealed class GuidDatabase : IDisposable
    {
        /// <summary>How many GUIDs one query asks about. Larger lists are split into several queries.</summary>
        public const int ChunkSize = 500;

        private SQLiteConnection? _connection;

        public GuidDatabase(string filePath)
        {
            FilePath = filePath;
            _connection = new SQLiteConnection(filePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        }

        public string FilePath { get; }

        private SQLiteConnection Connection => _connection ?? throw new ObjectDisposedException(nameof(GuidDatabase));

        /// <summary>The version of the SQLite library that answered, for example "3.54.1".</summary>
        public string SqliteVersion()
        {
            return Connection.ExecuteScalar<string>("select sqlite_version()");
        }

        /// <summary>True when both tables exist.</summary>
        public bool HasTables()
        {
            return Connection.GetTableInfo(nameof(FileEntry)).Count > 0 && Connection.GetTableInfo(nameof(UsageEntry)).Count > 0;
        }

        /// <summary>Drops and recreates both tables, so the database is empty.</summary>
        public void Reset()
        {
            Connection.DropTable<FileEntry>();
            Connection.DropTable<UsageEntry>();
            Connection.CreateTable<FileEntry>();
            Connection.CreateTable<UsageEntry>();
            Connection.CreateIndex(nameof(UsageEntry), nameof(UsageEntry.UserGuid));
            Connection.CreateIndex(nameof(UsageEntry), nameof(UsageEntry.ResourceGuid));
            Connection.CreateIndex(nameof(FileEntry), nameof(FileEntry.Path));
        }

        public void BeginTransaction()
        {
            Connection.BeginTransaction();
        }

        public void Commit()
        {
            Connection.Commit();
        }

        public void Rollback()
        {
            Connection.Rollback();
        }

        /// <summary>Adds or replaces a file and the files it uses. A file never counts as using itself.</summary>
        public void SetFile(Guid guid, string path, IEnumerable<Guid> uses, bool removeOldReferences)
        {
            if (removeOldReferences)
            {
                Connection.Execute("DELETE FROM UsageEntry WHERE UserGuid = ?", guid);
            }

            Connection.InsertOrReplace(new FileEntry(guid, path));
            Connection.InsertAll(uses.Where(resource => resource != guid).Distinct().Select(resource => new UsageEntry(guid, resource)).ToList(), "OR REPLACE");
        }

        /// <summary>Removes the file stored under this path and every row that names it, as user or as resource.</summary>
        public void RemoveFileByPath(string path)
        {
            foreach (Guid guid in Connection.Query<FileEntry>("SELECT * FROM FileEntry WHERE Path = ?", path).Select(file => file.Guid).ToList())
            {
                RemoveFileByGuid(guid);
            }
        }

        /// <summary>Forgets the file stored under this path but keeps the rows that say others use it (the file moved, it did not go away).</summary>
        public void ForgetPath(string path)
        {
            Connection.Execute("DELETE FROM FileEntry WHERE Path = ?", path);
        }

        public void RemoveFileByGuid(Guid guid)
        {
            Connection.Execute("DELETE FROM UsageEntry WHERE ResourceGuid = ? OR UserGuid = ?", guid, guid);
            Connection.Execute("DELETE FROM FileEntry WHERE Guid = ?", guid);
        }

        /// <summary>All files in the database by GUID.</summary>
        public Dictionary<Guid, FileEntry> GetAllFiles()
        {
            return Connection.Table<FileEntry>().ToDictionary(file => file.Guid);
        }

        /// <summary>The files the given files use, not counting the given files themselves, sorted by path.</summary>
        public List<FileEntry> LoadUsing(Guid[] guids)
        {
            return Collect(guids, placeholders =>
                "SELECT DISTINCT FileEntry.* FROM FileEntry JOIN UsageEntry ON UsageEntry.ResourceGuid = FileEntry.Guid " +
                $"WHERE UsageEntry.UserGuid IN ({placeholders})");
        }

        /// <summary>The given files, sorted by path.</summary>
        public List<FileEntry> LoadFiles(Guid[] guids)
        {
            return Collect(guids, placeholders => $"SELECT FileEntry.* FROM FileEntry WHERE FileEntry.Guid IN ({placeholders})", false);
        }

        /// <summary>The files that use any of the given files, not counting the given files themselves, sorted by path.</summary>
        public List<FileEntry> LoadUsedBy(Guid[] guids)
        {
            return Collect(guids, placeholders =>
                "SELECT DISTINCT FileEntry.* FROM FileEntry JOIN UsageEntry ON UsageEntry.UserGuid = FileEntry.Guid " +
                $"WHERE UsageEntry.ResourceGuid IN ({placeholders})");
        }

        /// <summary>Every file that at least one other file uses, with that count, most used first.</summary>
        public List<FileEntryCount> GetFileReferences()
        {
            return Connection.Query<FileEntryCount>(
                "SELECT FileEntry.*, COUNT(UsageEntry.ResourceGuid) AS ReferenceCount FROM FileEntry " +
                "JOIN UsageEntry ON FileEntry.Guid = UsageEntry.ResourceGuid AND UsageEntry.UserGuid <> UsageEntry.ResourceGuid " +
                "GROUP BY FileEntry.Guid ORDER BY ReferenceCount DESC, FileEntry.Path ASC").ToList();
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection = null;
        }

        private List<FileEntry> Collect(Guid[] guids, Func<string, string> buildSql, bool excludeTargets = true)
        {
            Dictionary<Guid, FileEntry> found = new Dictionary<Guid, FileEntry>();
            HashSet<Guid> targets = new HashSet<Guid>(guids);
            Guid[] distinct = targets.ToArray();

            for (int start = 0; start < distinct.Length; start += ChunkSize)
            {
                object[] chunk = distinct.Skip(start).Take(ChunkSize).Cast<object>().ToArray();
                string placeholders = string.Join(",", Enumerable.Repeat("?", chunk.Length));
                foreach (FileEntry file in Connection.Query<FileEntry>(buildSql(placeholders), chunk))
                {
                    if (!excludeTargets || !targets.Contains(file.Guid))
                    {
                        found[file.Guid] = file;
                    }
                }
            }

            return found.Values.OrderBy(file => file.Path, StringComparer.Ordinal).ToList();
        }
    }
}
