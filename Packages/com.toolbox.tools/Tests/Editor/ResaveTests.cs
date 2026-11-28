#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetResaver;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>Collects and resaves real temporary assets under Assets/, deleted again after each test.</summary>
    public class ResaveTests
    {
        private static readonly DateTime OldTime = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private string _root = "";
        private string _sub = "";
        private readonly List<string> _readOnlyFiles = new List<string>();

        private sealed class FakeFileOps : IResaveFileOps
        {
            public readonly List<string> Asked = new List<string>();
            public bool Answer = true;

            public bool MakeEditable(string assetPath)
            {
                Asked.Add(assetPath);
                return Answer;
            }
        }

        [SetUp]
        public void SetUp()
        {
            string name = "ResaveTest" + Guid.NewGuid().ToString("N").Substring(0, 8);
            _root = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets", name));
            _sub = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder(_root, "Sub"));
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string file in _readOnlyFiles)
            {
                if (File.Exists(file))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }
            }

            AssetDatabase.DeleteAsset(_root);
            AssetDatabase.Refresh();
        }

        private string MakeMaterial(string folder, string name)
        {
            string path = folder + "/" + name + ".mat";
            AssetDatabase.CreateAsset(new Material(Shader.Find("Hidden/InternalErrorShader")), path);
            return path;
        }

        private string MakeText(string folder, string name)
        {
            string path = folder + "/" + name + ".txt";
            File.WriteAllText(path, "hello");
            AssetDatabase.ImportAsset(path);
            return path;
        }

        private static DateTime Age(string path)
        {
            File.SetLastWriteTimeUtc(path, OldTime);
            return File.GetLastWriteTimeUtc(path);
        }

        private static void Drive(System.Collections.IEnumerator steps)
        {
            while (steps.MoveNext())
            {
            }
        }

        private static ResaveRunner Runner(IResaveFileOps ops, Action<int, int, string>? progress = null)
        {
            return new ResaveRunner(ResaveOptions.Defaults(), ops, progress);
        }

        [Test]
        public void IsResavable_OnlyAssetsPathsWithoutSkippedExtensions()
        {
            ResaveOptions options = ResaveOptions.Defaults();
            Assert.That(ResaveCollector.IsResavable("Assets/a.mat", options), Is.True);
            Assert.That(ResaveCollector.IsResavable("Assets/a.unity", options), Is.False);
            Assert.That(ResaveCollector.IsResavable("Assets/a.CS", options), Is.False, "extensions compare case-insensitively");
            Assert.That(ResaveCollector.IsResavable("Assets/a.dll", options), Is.False);
            Assert.That(ResaveCollector.IsResavable("Assets/a.shader", options), Is.False);
            Assert.That(ResaveCollector.IsResavable("Assets/a.cginc", options), Is.False);
            Assert.That(ResaveCollector.IsResavable("Packages/com.x/a.mat", options), Is.False);
        }

        [Test]
        public void IsResavable_PathThatOnlyStartsWithAssets_IsNotInsideAssets()
        {
            Assert.That(ResaveCollector.IsResavable("AssetsOther/a.mat", ResaveOptions.Defaults()), Is.False);
        }

        [Test]
        public void IsResavable_UsesTheConfiguredSkippedExtensions()
        {
            ResaveOptions options = new ResaveOptions(new[] { "mat" }, new string[0], 10);
            Assert.That(ResaveCollector.IsResavable("Assets/a.mat", options), Is.False, "extension given without a dot still matches");
            Assert.That(ResaveCollector.IsResavable("Assets/a.unity", options), Is.True, "defaults are replaced, not added to");
        }

        [Test]
        public void CollectSelection_ExpandsAFolderToTheAssetsInsideIt()
        {
            string a = MakeMaterial(_root, "A");
            string b = MakeMaterial(_sub, "B");
            string c = MakeText(_sub, "C");

            List<string> paths = ResaveCollector.CollectSelection(new[] { _root }, ResaveOptions.Defaults());

            Assert.That(paths, Is.EquivalentTo(new[] { a, b, c }));
            Assert.That(paths, Does.Not.Contain(_sub), "folders are never resaved");
        }

        [Test]
        public void CollectSelection_AFolderAndAFileInsideIt_ListsTheFileOnce()
        {
            string a = MakeMaterial(_root, "A");

            List<string> paths = ResaveCollector.CollectSelection(new[] { a, _root, a }, ResaveOptions.Defaults());

            Assert.That(paths, Is.EqualTo(new[] { a }));
        }

        [Test]
        public void CollectSelection_DropsEmptyPathsAndSkippedExtensions()
        {
            string a = MakeMaterial(_root, "A");
            string text = MakeText(_root, "T");
            ResaveOptions options = new ResaveOptions(new[] { ".txt" }, new string[0], 10);

            List<string> paths = ResaveCollector.CollectSelection(new[] { "", a, text, "Packages/x/y.mat" }, options);

            Assert.That(paths, Is.EqualTo(new[] { a }));
        }

        [Test]
        public void CollectAll_IncludesProjectAssetsAndLeavesOutFoldersAndPackages()
        {
            string a = MakeMaterial(_root, "A");

            List<string> paths = ResaveCollector.CollectAll(ResaveOptions.Defaults());

            Assert.That(paths, Does.Contain(a));
            Assert.That(paths, Does.Not.Contain(_root));
            Assert.That(paths.All(p => p.StartsWith("Assets/", StringComparison.Ordinal)), Is.True);
        }

        [Test]
        public void Run_WritesTheFileAgain()
        {
            string path = MakeMaterial(_root, "A");
            DateTime old = Age(path);
            ResaveRunner runner = Runner(new UnityResaveFileOps());

            Drive(runner.Run(new[] { path }));

            Assert.That(File.GetLastWriteTimeUtc(path), Is.GreaterThan(old), "the file was rewritten");
            Assert.That(runner.Result.Resaved, Is.EqualTo(1));
            Assert.That(runner.Result.Cancelled, Is.False);
        }

        [Test]
        public void Run_ShowsAssetsThatNeedTheInspectorForAFrame()
        {
            string path = MakeMaterial(_root, "A");
            ResaveRunner runner = Runner(new UnityResaveFileOps());
            System.Collections.IEnumerator steps = runner.Run(new[] { path });
            int pauses = 0;

            while (steps.MoveNext())
            {
                pauses++;
                Assert.That(Selection.activeObject, Is.Not.Null, "the material is selected while paused");
            }

            Assert.That(pauses, Is.EqualTo(1));
            Assert.That(runner.Result.Inspected, Is.EqualTo(1));
        }

        [Test]
        public void Run_PutsTheOriginalSelectionBack()
        {
            string path = MakeMaterial(_root, "A");
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(_root);
            Selection.activeObject = folder;

            Drive(Runner(new UnityResaveFileOps()).Run(new[] { path }));

            Assert.That(Selection.activeObject, Is.EqualTo(folder));
        }

        [Test]
        public void Run_CancelFromTheProgressBar_StopsEarlyAndSavesWhatWasDone()
        {
            string first = MakeMaterial(_root, "A");
            string second = MakeMaterial(_root, "B");
            string third = MakeMaterial(_root, "C");
            DateTime oldFirst = Age(first);
            DateTime oldSecond = Age(second);
            DateTime oldThird = Age(third);
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(_root);
            Selection.activeObject = folder;
            ResaveRunner runner = Runner(new UnityResaveFileOps(), (index, total, text) =>
            {
                if (index == 1)
                {
                    throw new ProgressBar.UserCancelledException();
                }
            });

            Drive(runner.Run(new[] { first, second, third }));

            Assert.That(runner.Result.Cancelled, Is.True);
            Assert.That(runner.Result.Resaved, Is.EqualTo(1));
            Assert.That(File.GetLastWriteTimeUtc(first), Is.GreaterThan(oldFirst), "work before the cancel is saved");
            Assert.That(File.GetLastWriteTimeUtc(second), Is.EqualTo(oldSecond));
            Assert.That(File.GetLastWriteTimeUtc(third), Is.EqualTo(oldThird));
            Assert.That(Selection.activeObject, Is.EqualTo(folder), "selection is restored after a cancel too");
        }

        [Test]
        public void Run_ReadOnlyFileWithNoVersionControl_IsSkippedAndLeftAlone()
        {
            string locked = MakeMaterial(_root, "Locked");
            string open = MakeMaterial(_root, "Open");
            DateTime oldLocked = Age(locked);
            Age(open);
            File.SetAttributes(locked, FileAttributes.ReadOnly);
            _readOnlyFiles.Add(locked);
            ResaveRunner runner = Runner(new UnityResaveFileOps());

            Drive(runner.Run(new[] { locked, open }));

            Assert.That(runner.Result.SkippedNotEditable, Is.EqualTo(1));
            Assert.That(runner.Result.Resaved, Is.EqualTo(1));
            Assert.That(File.GetLastWriteTimeUtc(locked), Is.EqualTo(oldLocked));
            Assert.That(File.GetLastWriteTimeUtc(open), Is.GreaterThan(OldTime));
        }

        [Test]
        public void Run_AsksTheFileOpsForEveryPath_AndSkipsWhenRefused()
        {
            string a = MakeMaterial(_root, "A");
            string b = MakeMaterial(_root, "B");
            DateTime oldA = Age(a);
            FakeFileOps ops = new FakeFileOps { Answer = false };
            ResaveRunner runner = Runner(ops);

            Drive(runner.Run(new[] { a, b }));

            Assert.That(ops.Asked, Is.EqualTo(new[] { a, b }));
            Assert.That(runner.Result.SkippedNotEditable, Is.EqualTo(2));
            Assert.That(runner.Result.Resaved, Is.EqualTo(0));
            Assert.That(File.GetLastWriteTimeUtc(a), Is.EqualTo(oldA));
        }

        [Test]
        public void Run_ReportsProgressForEachPath()
        {
            string a = MakeMaterial(_root, "A");
            string b = MakeText(_root, "B");
            List<int> seen = new List<int>();
            ResaveRunner runner = Runner(new UnityResaveFileOps(), (index, total, text) =>
            {
                if (text == a || text == b)
                {
                    seen.Add(index);
                }

                Assert.That(total, Is.EqualTo(2));
            });

            Drive(runner.Run(new[] { a, b }));

            Assert.That(seen, Is.EqualTo(new[] { 0, 1 }));
        }

        [Test]
        public void Run_ScriptableObjectWithoutInspectorOrOnValidate_IsNotShown()
        {
            string path = _root + "/So.asset";
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ScriptableObject>(), path);
            ResaveRunner runner = Runner(new UnityResaveFileOps());

            Drive(runner.Run(new[] { path }));

            Assert.That(runner.Result.Inspected, Is.EqualTo(0));
            Assert.That(runner.Result.Resaved, Is.EqualTo(1));
        }

        [Test]
        public void Settings_DefaultsMatchTheCoreUtilsFilter()
        {
            ResaveOptions options = ResaveSettings.instance.ToOptions();
            Assert.That(options.SkippedExtensions, Is.EquivalentTo(new[] { ".unity", ".cs", ".dll", ".shader", ".cginc" }));
            Assert.That(options.GroupSize, Is.EqualTo(1000));
        }
    }
}
