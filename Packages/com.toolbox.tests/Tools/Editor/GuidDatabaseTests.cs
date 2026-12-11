#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Toolbox.Tools.Editor.AssetUsages;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>The reference database against a temporary file. The project's own database is never opened.</summary>
    public class GuidDatabaseTests
    {
        private string _file = string.Empty;
        private GuidDatabase _database = null!;

        [SetUp]
        public void SetUp()
        {
            _file = Path.Combine(Path.GetTempPath(), "toolbox-guiddb-" + Guid.NewGuid().ToString("N") + ".db");
            _database = new GuidDatabase(_file);
            _database.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            _database.Dispose();
            if (File.Exists(_file))
            {
                File.Delete(_file);
            }
        }

        private static Guid NewGuid()
        {
            return Guid.NewGuid();
        }

        [Test]
        public void QueriesRunOnTheCurrentSqliteLibrary()
        {
            Assert.AreEqual("3.54.1", _database.SqliteVersion());
        }

        [Test]
        public void ANewDatabaseHasBothTables()
        {
            Assert.IsTrue(_database.HasTables());
        }

        [Test]
        public void UsedByAndUsingFollowTheStoredReferences()
        {
            Guid texture = NewGuid();
            Guid material = NewGuid();
            _database.SetFile(texture, "Assets/Tex.png", Array.Empty<Guid>(), false);
            _database.SetFile(material, "Assets/Mat.mat", new[] { texture }, false);

            CollectionAssert.AreEqual(new[] { "Assets/Mat.mat" }, _database.LoadUsedBy(new[] { texture }).Select(f => f.Path).ToArray());
            CollectionAssert.AreEqual(new[] { "Assets/Tex.png" }, _database.LoadUsing(new[] { material }).Select(f => f.Path).ToArray());
            Assert.IsEmpty(_database.LoadUsedBy(new[] { material }));
        }

        [Test]
        public void APathWithAQuoteIsStoredFoundAndRemoved()
        {
            // CoreUtils pasted the path between double quotes in the SQL text, so a quote in a path broke the statement.
            const string path = "Assets/It's \"quoted\" Mat.mat";
            Guid texture = NewGuid();
            Guid material = NewGuid();
            _database.SetFile(texture, "Assets/Tex.png", Array.Empty<Guid>(), false);
            _database.SetFile(material, path, new[] { texture }, false);

            Assert.AreEqual(path, _database.LoadUsedBy(new[] { texture }).Single().Path);

            _database.RemoveFileByPath(path);

            Assert.IsEmpty(_database.LoadFiles(new[] { material }));
            Assert.IsEmpty(_database.LoadUsedBy(new[] { texture }));
        }

        [Test]
        public void APathThatLooksLikeSqlIsOnlyData()
        {
            const string path = "Assets/x\"; DROP TABLE FileEntry; --.mat";
            Guid material = NewGuid();
            _database.SetFile(material, path, Array.Empty<Guid>(), false);

            _database.RemoveFileByPath(path);
            _database.RemoveFileByPath("Assets/other' OR '1'='1");

            Assert.IsTrue(_database.HasTables());
            Assert.IsEmpty(_database.GetAllFiles());
        }

        [Test]
        public void RemovingAFileByPathAlsoRemovesTheRowsThatNameIt()
        {
            // CoreUtils deleted the FileEntry first, then looked for UsageEntry rows through that FileEntry, so none were found.
            Guid texture = NewGuid();
            Guid material = NewGuid();
            Guid scene = NewGuid();
            _database.SetFile(texture, "Assets/Tex.png", Array.Empty<Guid>(), false);
            _database.SetFile(material, "Assets/Mat.mat", new[] { texture }, false);
            _database.SetFile(scene, "Assets/Main.unity", new[] { material }, false);

            _database.RemoveFileByPath("Assets/Mat.mat");

            Assert.IsEmpty(_database.LoadUsedBy(new[] { texture }));
            Assert.IsEmpty(_database.LoadUsing(new[] { scene }));
        }

        [Test]
        public void ForgettingAnOldPathKeepsWhoUsesTheFile()
        {
            // A moved file keeps its GUID. CoreUtils removed every row that named it, so nothing used it after the move.
            Guid texture = NewGuid();
            Guid material = NewGuid();
            _database.SetFile(texture, "Assets/Tex.png", Array.Empty<Guid>(), false);
            _database.SetFile(material, "Assets/Mat.mat", new[] { texture }, false);

            _database.ForgetPath("Assets/Tex.png");
            _database.SetFile(texture, "Assets/Moved/Tex.png", Array.Empty<Guid>(), true);

            Assert.AreEqual("Assets/Mat.mat", _database.LoadUsedBy(new[] { texture }).Single().Path);
            Assert.AreEqual("Assets/Moved/Tex.png", _database.LoadFiles(new[] { texture }).Single().Path);
        }

        [Test]
        public void ReplacingAFileDropsItsOldReferences()
        {
            Guid first = NewGuid();
            Guid second = NewGuid();
            Guid user = NewGuid();
            _database.SetFile(first, "Assets/A.png", Array.Empty<Guid>(), false);
            _database.SetFile(second, "Assets/B.png", Array.Empty<Guid>(), false);
            _database.SetFile(user, "Assets/U.mat", new[] { first }, false);

            _database.SetFile(user, "Assets/U.mat", new[] { second }, true);

            Assert.IsEmpty(_database.LoadUsedBy(new[] { first }));
            Assert.AreEqual("Assets/U.mat", _database.LoadUsedBy(new[] { second }).Single().Path);
        }

        [Test]
        public void ALongListOfGuidsIsAnsweredOnceAndWithoutTheTargetsThemselves()
        {
            // 1200 targets need three queries. The user must still appear once, and a target that is also a user must not.
            Guid user = NewGuid();
            List<Guid> resources = Enumerable.Range(0, 1200).Select(_ => NewGuid()).ToList();
            foreach (Guid resource in resources)
            {
                _database.SetFile(resource, "Assets/R/" + resource.ToString("N") + ".png", Array.Empty<Guid>(), false);
            }

            _database.SetFile(user, "Assets/User.prefab", resources, false);

            List<FileEntry> usedBy = _database.LoadUsedBy(resources.ToArray());
            Assert.AreEqual(1, usedBy.Count);
            Assert.AreEqual("Assets/User.prefab", usedBy[0].Path);

            resources.Add(user);
            Assert.IsEmpty(_database.LoadUsedBy(resources.ToArray()).Where(f => f.Guid == user));
            Assert.AreEqual(1200, _database.LoadUsing(new[] { user }).Count);
            Assert.AreEqual(1201, _database.LoadFiles(resources.ToArray()).Count);
        }

        [Test]
        public void AFileDoesNotCountAsUsingItself()
        {
            Guid texture = NewGuid();
            Guid material = NewGuid();
            _database.SetFile(texture, "Assets/Tex.png", new[] { texture }, false);
            _database.SetFile(material, "Assets/Mat.mat", new[] { texture, material }, false);

            List<FileEntryCount> counts = _database.GetFileReferences();

            Assert.AreEqual(1, counts.Count);
            Assert.AreEqual("Assets/Tex.png", counts[0].Path);
            Assert.AreEqual(1, counts[0].ReferenceCount);
        }

        [Test]
        public void FileReferencesAreSortedMostUsedFirst()
        {
            Guid popular = NewGuid();
            Guid rare = NewGuid();
            _database.SetFile(popular, "Assets/Popular.png", Array.Empty<Guid>(), false);
            _database.SetFile(rare, "Assets/Rare.png", Array.Empty<Guid>(), false);
            _database.SetFile(NewGuid(), "Assets/A.mat", new[] { popular, rare }, false);
            _database.SetFile(NewGuid(), "Assets/B.mat", new[] { popular }, false);

            List<FileEntryCount> counts = _database.GetFileReferences();

            CollectionAssert.AreEqual(new[] { "Assets/Popular.png", "Assets/Rare.png" }, counts.Select(c => c.Path).ToArray());
            CollectionAssert.AreEqual(new[] { 2, 1 }, counts.Select(c => c.ReferenceCount).ToArray());
        }

        [Test]
        public void ADisposedDatabaseRefusesQueries()
        {
            _database.Dispose();
            Assert.Throws<ObjectDisposedException>(() => _database.HasTables());
        }
    }
}
