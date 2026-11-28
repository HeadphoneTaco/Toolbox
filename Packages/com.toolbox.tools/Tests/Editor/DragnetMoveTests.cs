#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Toolbox.Tools.Editor.AssetDragnet;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>Moves plain files in a temporary folder, and real assets under Assets/ (cleaned up after each test).</summary>
    public class DragnetMoveTests
    {
        private string _tempRoot = "";
        private string _assetRoot = "";

        [SetUp]
        public void SetUp()
        {
            _tempRoot = Path.Combine(Path.GetTempPath(), "dragnet-" + System.Guid.NewGuid().ToString("N")).Replace('\\', '/');
            Directory.CreateDirectory(_tempRoot);
            string guid = AssetDatabase.CreateFolder("Assets", "DragnetTest" + System.Guid.NewGuid().ToString("N").Substring(0, 8));
            _assetRoot = AssetDatabase.GUIDToAssetPath(guid);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempRoot))
            {
                Directory.Delete(_tempRoot, true);
            }

            if (_assetRoot.Length > 0)
            {
                AssetDatabase.DeleteAsset(_assetRoot);
                AssetDatabase.Refresh();
            }
        }

        private static DragnetRule Rule(string find, string replace)
        {
            return new DragnetRule { SearchPattern = find, ReplacePattern = replace };
        }

        private string MakeFile(string relative, string content = "x")
        {
            string path = _tempRoot + "/" + relative;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
            return path;
        }

        private string MakeAsset(string relative, string content = "text")
        {
            string path = _assetRoot + "/" + relative;
            string? folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
            Directory.CreateDirectory(folder!);
            File.WriteAllText(path, content);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return path;
        }

        [Test]
        public void PlainFilesMoveAndEmptyFoldersAreRemoved()
        {
            MakeFile("old/deep/a.txt", "A");
            MakeFile("old/b.txt", "B");
            DragnetPlan plan = DragnetEngine.BuildPlan(_tempRoot, new[] { "old/deep/a.txt", "old/b.txt" }, new[] { Rule("^old/", "new/") });

            DragnetMoveResult result = DragnetMover.Execute(plan, new SystemDragnetFileOps(), _tempRoot);

            Assert.AreEqual(2, result.Moved);
            Assert.AreEqual("A", File.ReadAllText(_tempRoot + "/new/deep/a.txt"));
            Assert.AreEqual("B", File.ReadAllText(_tempRoot + "/new/b.txt"));
            Assert.IsFalse(Directory.Exists(_tempRoot + "/old"), "old/deep and then old are both removed");
            Assert.IsTrue(Directory.Exists(_tempRoot), "The root itself is never removed");
        }

        [Test]
        public void FoldersThatStillHoldFilesAreKept()
        {
            MakeFile("old/a.txt");
            MakeFile("old/keep.log");
            DragnetPlan plan = DragnetEngine.BuildPlan(_tempRoot, new[] { "old/a.txt" }, new[] { Rule("^old/", "new/") });

            DragnetMover.Execute(plan, new SystemDragnetFileOps(), _tempRoot);

            Assert.IsTrue(File.Exists(_tempRoot + "/old/keep.log"));
            Assert.IsTrue(File.Exists(_tempRoot + "/new/a.txt"));
        }

        [Test]
        public void ConflictingTargetsMoveOnlyTheFirstFile()
        {
            MakeFile("a/x.txt", "from a");
            MakeFile("b/x.txt", "from b");
            DragnetPlan plan = DragnetEngine.BuildPlan(_tempRoot, new[] { "a/x.txt", "b/x.txt" }, new[] { Rule("^[ab]/", "c/") });

            DragnetMoveResult result = DragnetMover.Execute(plan, new SystemDragnetFileOps(), _tempRoot);

            Assert.AreEqual(1, result.Moved);
            Assert.AreEqual(1, result.Skipped);
            Assert.AreEqual(1, result.Warnings.Count);
            Assert.AreEqual("from a", File.ReadAllText(_tempRoot + "/c/x.txt"));
            Assert.AreEqual("from b", File.ReadAllText(_tempRoot + "/b/x.txt"), "The skipped file is untouched");
        }

        [Test]
        public void ExistingTargetFileIsNeverOverwritten()
        {
            MakeFile("a/x.txt", "new");
            MakeFile("b/x.txt", "precious");
            DragnetPlan plan = DragnetEngine.BuildPlan(_tempRoot, new[] { "a/x.txt" }, new[] { Rule("^a/", "b/") });

            DragnetMoveResult result = DragnetMover.Execute(plan, new SystemDragnetFileOps(), _tempRoot);

            Assert.AreEqual(0, result.Moved);
            Assert.AreEqual(1, result.Skipped);
            Assert.AreEqual("precious", File.ReadAllText(_tempRoot + "/b/x.txt"));
            Assert.AreEqual("new", File.ReadAllText(_tempRoot + "/a/x.txt"));
        }

        [Test]
        public void CancelStopsTheMoveAndSaysSo()
        {
            MakeFile("a/1.txt");
            MakeFile("a/2.txt");
            DragnetPlan plan = DragnetEngine.BuildPlan(_tempRoot, new[] { "a/1.txt", "a/2.txt" }, new[] { Rule("^a/", "b/") });
            int calls = 0;

            DragnetMoveResult result = DragnetMover.Execute(plan, new SystemDragnetFileOps(), _tempRoot, (fraction, message) => ++calls > 1);

            Assert.IsTrue(result.Cancelled);
            Assert.AreEqual(1, result.Moved);
            Assert.IsTrue(result.Warnings.Any(w => w.Contains("cancelled")));
        }

        [Test]
        public void ExternalConfigListsFilesAndMovesThem()
        {
            MakeFile("old/a.txt");
            ExternalDragnetConfig config = ScriptableObject.CreateInstance<ExternalDragnetConfig>();
            try
            {
                config.RootFolder = _tempRoot + "/";
                config.Rules.Add(Rule("^old/", "new/"));
                config.RefreshAssetPaths();
                Assert.IsNull(config.Error);
                CollectionAssert.AreEqual(new[] { "old/a.txt" }, config.AssetPaths.ToArray());
                Assert.AreEqual(1, config.Plan.Changes.Count);

                DragnetMoveResult result = config.MoveAll();

                Assert.AreEqual(1, result.Moved);
                Assert.IsTrue(File.Exists(_tempRoot + "/new/a.txt"));
                CollectionAssert.AreEqual(new[] { "new/a.txt" }, config.AssetPaths.ToArray());
                Assert.AreEqual(0, config.Plan.Changes.Count);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void ExternalConfigWithMissingRootReportsAnError()
        {
            ExternalDragnetConfig config = ScriptableObject.CreateInstance<ExternalDragnetConfig>();
            try
            {
                config.RootFolder = _tempRoot + "/does-not-exist";
                Assert.IsNotNull(config.Error);
                Assert.AreEqual(0, config.AssetPaths.Count);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void InvalidIncludePatternOnAConfigIsAnErrorNotACrash()
        {
            // Bug fixed: an invalid include or exclude pattern used to leave the file list null.
            MakeFile("a.txt");
            ExternalDragnetConfig config = ScriptableObject.CreateInstance<ExternalDragnetConfig>();
            try
            {
                config.RootFolder = _tempRoot;
                config.IncludePattern = "(";
                config.Rules.Add(Rule("a", "b"));
                Assert.IsNotNull(config.Error);
                Assert.AreEqual(0, config.AssetPaths.Count);
                Assert.AreEqual(0, config.Plan.Changes.Count);
                Assert.DoesNotThrow(() => config.MoveAll());
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void MovingAssetsKeepsTheirGuids()
        {
            string first = MakeAsset("src/one.txt", "one");
            string second = MakeAsset("src/two.txt", "two");
            string guidOne = AssetDatabase.AssetPathToGUID(first);
            string guidTwo = AssetDatabase.AssetPathToGUID(second);
            Assert.IsNotEmpty(guidOne);

            string relativeRoot = _assetRoot;
            DragnetPlan plan = DragnetEngine.BuildPlan(relativeRoot, new[] { "src/one.txt", "src/two.txt" }, new[] { Rule("^src/", "dst/nested/") });
            DragnetMoveResult result = DragnetMover.Execute(plan, new AssetDatabaseDragnetFileOps(), relativeRoot);

            Assert.AreEqual(2, result.Moved, string.Join("; ", result.Errors));
            Assert.AreEqual(_assetRoot + "/dst/nested/one.txt", AssetDatabase.GUIDToAssetPath(guidOne));
            Assert.AreEqual(_assetRoot + "/dst/nested/two.txt", AssetDatabase.GUIDToAssetPath(guidTwo));
            Assert.AreEqual(guidOne, AssetDatabase.AssetPathToGUID(_assetRoot + "/dst/nested/one.txt"));
            Assert.IsFalse(AssetDatabase.IsValidFolder(_assetRoot + "/src"), "The emptied source folder is removed");
        }

        [Test]
        public void RenamingAnAssetInPlaceKeepsItsGuid()
        {
            string path = MakeAsset("one.txt");
            string guid = AssetDatabase.AssetPathToGUID(path);

            DragnetPlan plan = DragnetEngine.BuildPlan(_assetRoot, new[] { "one.txt" }, new[] { Rule("one", "renamed") });
            DragnetMoveResult result = DragnetMover.Execute(plan, new AssetDatabaseDragnetFileOps(), _assetRoot);

            Assert.AreEqual(1, result.Moved, string.Join("; ", result.Errors));
            Assert.AreEqual(_assetRoot + "/renamed.txt", AssetDatabase.GUIDToAssetPath(guid));
        }

        [Test]
        public void ChangingTheExtensionOfAnAssetKeepsItsGuid()
        {
            string path = MakeAsset("one.txt");
            string guid = AssetDatabase.AssetPathToGUID(path);

            DragnetPlan plan = DragnetEngine.BuildPlan(_assetRoot, new[] { "one.txt" }, new[] { Rule("\\.txt$", ".bytes") });
            DragnetMoveResult result = DragnetMover.Execute(plan, new AssetDatabaseDragnetFileOps(), _assetRoot);

            Assert.AreEqual(1, result.Moved, string.Join("; ", result.Errors));
            Assert.AreEqual(_assetRoot + "/one.bytes", AssetDatabase.GUIDToAssetPath(guid));
        }

        [Test]
        public void UnityConfigMovesAssetsAndKeepsGuids()
        {
            string path = MakeAsset("a/dragnetprobe.txt");
            string guid = AssetDatabase.AssetPathToGUID(path);
            UnityDragnetConfig config = ScriptableObject.CreateInstance<UnityDragnetConfig>();
            try
            {
                config.AssetFilter = "dragnetprobe";
                string folderName = Path.GetFileName(_assetRoot);
                config.IncludePattern = "^" + folderName + "/";
                config.Rules.Add(Rule("/a/", "/b/"));
                config.RefreshAssetPaths();
                Assert.AreEqual(1, config.Plan.Changes.Count);

                DragnetMoveResult result = config.MoveAll();

                Assert.AreEqual(1, result.Moved, string.Join("; ", result.Errors));
                Assert.AreEqual(_assetRoot + "/b/dragnetprobe.txt", AssetDatabase.GUIDToAssetPath(guid));
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void ConflictingAssetTargetsLeaveTheSecondAssetAlone()
        {
            string a = MakeAsset("a/same.txt", "a");
            string b = MakeAsset("b/same.txt", "b");
            string guidB = AssetDatabase.AssetPathToGUID(b);

            DragnetPlan plan = DragnetEngine.BuildPlan(_assetRoot, new[] { "a/same.txt", "b/same.txt" }, new[] { Rule("^[ab]/", "c/") });
            DragnetMoveResult result = DragnetMover.Execute(plan, new AssetDatabaseDragnetFileOps(), _assetRoot);

            Assert.AreEqual(1, result.Moved);
            Assert.AreEqual(b, AssetDatabase.GUIDToAssetPath(guidB));
            Assert.IsNotNull(a);
        }

        [Test]
        public void WindowBuildsItsViewForATemporaryConfig()
        {
            DragnetWindow window = DragnetWindow.Init(null);
            try
            {
                Assert.IsNotNull(window.Config);
                Assert.IsNotNull(window.rootVisualElement.Q("move-all"));
                Assert.IsNotNull(window.rootVisualElement.Q("add-rule"));
                Assert.IsNotNull(window.rootVisualElement.Q("include-field"));
            }
            finally
            {
                window.Close();
            }
        }
    }
}
