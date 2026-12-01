#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// Keeps the asset reference database (Library/GuidRefs.db) in step with the project and answers "what uses what".
    /// The database is filled by a full scan, refilled weekly, and updated from the asset change hub after every import.
    /// Derived from CoreUtils GuidDataService (MIT, see Third Party Notices.md).
    /// </summary>
    public static class GuidDataService
    {
        private const string DatabaseFileName = "GuidRefs.db";
        private const string LastScanKey = "Toolbox.AssetUsages.LastScan";
        private const string LogPrefix = "<color=#cc00ff>AssetUsages</color> : ";

        private static GuidDatabase? _database;
        private static bool _initialized;
        private static bool _testMode;
        private static bool _hubSubscribed;
        private static bool _openFailureLogged;
        private static DateTime _lastScan = DateTime.MinValue;

        private enum RefreshSteps
        {
            [ProgressStep("Gathering Files")] GatherFiles,
            [ProgressStep("Scanning Files for References", 20)] ScanFiles
        }

        /// <summary>Raised after the database changed (an import batch, a full scan, or a settings switch).</summary>
        public static event Action<AssetChanges>? Updated;

        /// <summary>Where the project's database file lives. It is a cache in Library/, rebuilt when missing.</summary>
        public static string DatabasePath => Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "Library", DatabaseFileName);

        /// <summary>True when the "Disable GUID Database" switch is on.</summary>
        public static bool IsDisabled => !_testMode && AssetUsagesSettings.instance.DisableGuidDatabase;

        /// <summary>True when the database is open and can answer.</summary>
        public static bool IsAvailable => _initialized && _database != null && !IsDisabled;

        [InitializeOnLoadMethod]
        private static void AutoInit()
        {
            AssemblyReloadEvents.beforeAssemblyReload += CloseProjectDatabase;
            EditorApplication.quitting += CloseProjectDatabase;

            if (Application.isPlaying)
            {
                return;
            }

            EditorApplication.delayCall += Init;
        }

        /// <summary>Opens the database and, when it is new or a week old, fills it. Does nothing when disabled or already open.</summary>
        public static void Init()
        {
            InitCore(out bool _);
        }

        private static bool InitCore(out bool refreshed)
        {
            refreshed = false;
            if (_initialized || IsDisabled)
            {
                return _initialized;
            }

            if (!OpenProjectDatabase())
            {
                return false;
            }

            _initialized = true;
            Subscribe();

            if (!_database!.HasTables())
            {
                RefreshCore();
                refreshed = true;
                return true;
            }

            if (!AssetUsagesSettings.instance.DisableWeeklyScans)
            {
                _lastScan = DateTime.TryParse(EditorPrefs.GetString(LastScanKey), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed)
                    ? parsed
                    : DateTime.MinValue;

                if (_lastScan < DateTime.Today - TimeSpan.FromDays(7))
                {
                    RefreshCore();
                    refreshed = true;
                }
            }

            return true;
        }

        /// <summary>Switches the database on or off, saves the shared setting and tells the windows.</summary>
        public static void SetDisabled(bool disabled)
        {
            AssetUsagesSettings settings = AssetUsagesSettings.instance;
            if (settings.DisableGuidDatabase != disabled)
            {
                settings.DisableGuidDatabase = disabled;
                settings.SaveSettings();
            }

            if (!disabled)
            {
                Init();
            }

            RaiseUpdated(new AssetChanges(null, null, null, null));
        }

        /// <summary>Drops and refills the whole database from the AssetDatabase.</summary>
        public static void Refresh()
        {
            bool wasInitialized = _initialized;
            if (!InitCore(out bool refreshed))
            {
                return;
            }

            if (!(refreshed && !wasInitialized))
            {
                RefreshCore();
            }

            RaiseUpdated(new AssetChanges(null, null, null, null));
        }

        /// <summary>The SQLite library version that answers queries, for example "3.54.1". Null when the database is not open.</summary>
        public static string? SqliteVersion()
        {
            return Run<string>(database => database.SqliteVersion(), null);
        }

        /// <summary>The files that the given files use, sorted by path.</summary>
        public static List<FileEntry> LoadUsing(Guid[] guids)
        {
            return Run(database => database.LoadUsing(guids), new List<FileEntry>())!;
        }

        /// <summary>The given files as stored in the database, sorted by path.</summary>
        public static List<FileEntry> LoadFiles(Guid[] guids)
        {
            return Run(database => database.LoadFiles(guids), new List<FileEntry>())!;
        }

        /// <summary>The files that use any of the given files, sorted by path.</summary>
        public static List<FileEntry> LoadUsedBy(Guid[] guids)
        {
            return Run(database => database.LoadUsedBy(guids), new List<FileEntry>())!;
        }

        /// <summary>Every file that something uses, with the number of users, most used first.</summary>
        public static List<FileEntryCount> GetFileReferences()
        {
            return Run(database => database.GetFileReferences(), new List<FileEntryCount>())!;
        }

        /// <summary>
        /// Test seam: runs everything against a database at <paramref name="databasePath"/> instead of the project's
        /// until the returned object is disposed. The project's own database is not touched.
        /// </summary>
        internal static IDisposable UseTestDatabase(string databasePath)
        {
            return new TestScope(databasePath);
        }

        /// <summary>Test seam: lets a test database receive the asset change hub's notices. Off by default so a test's own imports do not leak in.</summary>
        internal static bool TestListensToHub { get; set; }

        private static void OnHubChanged(AssetChanges changes)
        {
            if (_testMode && !TestListensToHub)
            {
                return;
            }

            OnAssetsChanged(changes);
        }

        /// <summary>Applies one batch of asset changes to the database. Called by the asset change hub.</summary>
        internal static void OnAssetsChanged(AssetChanges changes)
        {
            GuidDatabase? database = _database;
            if (database == null || !_initialized || IsDisabled)
            {
                return;
            }

            try
            {
                database.BeginTransaction();
                try
                {
                    foreach (string path in changes.Deleted)
                    {
                        database.RemoveFileByPath(path);
                    }

                    // A moved file keeps its GUID, so only its old path is forgotten; the rows that say others use it stay.
                    foreach (string path in changes.MovedFrom)
                    {
                        database.ForgetPath(path);
                    }

                    foreach (string path in changes.Imported.Concat(changes.MovedTo).Distinct())
                    {
                        UpdateFileByPath(database, path);
                    }

                    database.Commit();
                }
                catch
                {
                    database.Rollback();
                    throw;
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"{LogPrefix}Unable to update the database after an asset change. {exception.Message}");
                return;
            }

            RaiseUpdated(changes);
        }

        private static T? Run<T>(Func<GuidDatabase, T> query, T? fallback)
        {
            Init();
            GuidDatabase? database = _database;
            if (database == null || !_initialized || IsDisabled)
            {
                return fallback;
            }

            try
            {
                return query(database);
            }
            catch (Exception exception)
            {
                Debug.LogError($"{LogPrefix}Database query failed. {exception.Message}");
                return fallback;
            }
        }

        private static bool OpenProjectDatabase()
        {
            if (_database != null)
            {
                return true;
            }

            try
            {
                _database = new GuidDatabase(DatabasePath);
                _database.SqliteVersion();
                return true;
            }
            catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException or SQLite4Unity3d.SQLiteException)
            {
                _database?.Dispose();
                _database = null;
                if (!_openFailureLogged)
                {
                    _openFailureLogged = true;
                    Debug.LogError($"{LogPrefix}Could not open the reference database ({exception.GetType().Name}: {exception.Message}). The SQLite library may not match this editor's CPU; restart Unity or turn the database off in Project Settings > Toolbox.");
                }

                return false;
            }
        }

        private static void CloseProjectDatabase()
        {
            if (_testMode)
            {
                return;
            }

            _database?.Dispose();
            _database = null;
            _initialized = false;
        }

        private static void Subscribe()
        {
            if (_hubSubscribed)
            {
                return;
            }

            _hubSubscribed = true;
            AssetChangeHub.Changed += OnHubChanged;
        }

        private static void RefreshCore()
        {
            GuidDatabase database = _database!;
            Debug.Log($"{LogPrefix}Refreshing the database. (Last refresh: {_lastScan})");

            ProgressBarEnum<RefreshSteps> progress = new ProgressBarEnum<RefreshSteps>("Refreshing Guid Reference Database", true, _testMode);
            database.Reset();
            progress.StartStep(RefreshSteps.GatherFiles);
            DateTime startTime = DateTime.Now;
            database.BeginTransaction();

            try
            {
                ScanAssetDatabase(database, progress);
            }
            catch (ProgressBar.UserCancelledException)
            {
                Debug.LogWarning($"{LogPrefix}Scan incomplete due to cancellation.");
            }
            finally
            {
                database.Commit();
                progress.Done();
            }

            _lastScan = startTime;
            if (!_testMode)
            {
                EditorPrefs.SetString(LastScanKey, _lastScan.ToString(CultureInfo.InvariantCulture));
            }
        }

        private static void ScanAssetDatabase(GuidDatabase database, ProgressBarEnum<RefreshSteps> progress)
        {
            string[] allAssetPaths = AssetDatabase.GetAllAssetPaths();
            ProgressBarCounted scanProgress = new ProgressBarCounted(progress.StartStep(RefreshSteps.ScanFiles), allAssetPaths.Length);

            for (int i = 0; i < allAssetPaths.Length; i++)
            {
                string path = allAssetPaths[i];
                if (!IsValidFile(path))
                {
                    continue;
                }

                scanProgress.StartStep(i, "Scanning " + Path.GetFileNameWithoutExtension(path));
                UpdateFileByPath(database, path, false);
            }
        }

        private static bool IsValidFile(string path)
        {
            return File.Exists(path) && !path.Contains(":/");
        }

        private static void UpdateFileByPath(GuidDatabase database, string path, bool removeOldReferences = true)
        {
            // Folders and virtual paths are not files; the full scan skips them, so an import must too.
            if (!IsValidFile(path))
            {
                return;
            }

            string guidText = AssetDatabase.AssetPathToGUID(path);
            if (!Guid.TryParse(guidText, out Guid guid))
            {
                return;
            }

            try
            {
                database.SetFile(guid, path, DependencyGuids(path), removeOldReferences);
            }
            catch (Exception exception)
            {
                Debug.LogError($"{LogPrefix}Unable to update path '{path}' (guid = {guid}) because {exception.Message}");
            }
        }

        private static IEnumerable<Guid> DependencyGuids(string path)
        {
            foreach (string dependency in AssetDatabase.GetDependencies(path, false))
            {
                // Dependencies that are not assets have no GUID; they are left out instead of failing the whole file.
                if (Guid.TryParse(AssetDatabase.AssetPathToGUID(dependency), out Guid guid))
                {
                    yield return guid;
                }
            }
        }

        private static void RaiseUpdated(AssetChanges changes)
        {
            Updated?.Invoke(changes);
        }

        private sealed class TestScope : IDisposable
        {
            private readonly GuidDatabase? _savedDatabase;
            private readonly bool _savedInitialized;
            private readonly bool _savedTestMode;
            private readonly DateTime _savedLastScan;

            public TestScope(string databasePath)
            {
                _savedDatabase = _database;
                _savedInitialized = _initialized;
                _savedTestMode = _testMode;
                _savedLastScan = _lastScan;
                _database = new GuidDatabase(databasePath);
                _database.Reset();
                _initialized = true;
                _testMode = true;
                TestListensToHub = false;
                Subscribe();
            }

            public void Dispose()
            {
                _database?.Dispose();
                _database = _savedDatabase;
                _initialized = _savedInitialized;
                _testMode = _savedTestMode;
                _lastScan = _savedLastScan;
                TestListensToHub = false;
            }
        }
    }
}
