#nullable enable
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class AssetChangeHubTests
    {
        private const string Folder = "Assets/ToolboxHubTestTemp";

        private readonly List<AssetChanges> _notices = new List<AssetChanges>();

        private void OnChanged(AssetChanges changes) => _notices.Add(changes);

        [SetUp]
        public void SetUp()
        {
            _notices.Clear();
            DeleteFolder();
            AssetChangeHub.Changed += OnChanged;
        }

        [TearDown]
        public void TearDown()
        {
            AssetChangeHub.Changed -= OnChanged;
            DeleteFolder();
            AssetDatabase.Refresh();
        }

        private static void DeleteFolder()
        {
            if (AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.DeleteAsset(Folder);
            }
            else if (Directory.Exists(Folder))
            {
                Directory.Delete(Folder, true);
            }
        }

        private static IEnumerator Frames()
        {
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }
        }

        private IEnumerator CreateFile(string path)
        {
            AssetDatabase.CreateFolder("Assets", "ToolboxHubTestTemp");
            yield return Frames();
            File.WriteAllText(path, "hello");
            AssetDatabase.ImportAsset(path);
            yield return Frames();
            _notices.Clear();
        }

        [UnityTest]
        public IEnumerator Create_SendsOneNoticeWithTheFile()
        {
            AssetDatabase.CreateFolder("Assets", "ToolboxHubTestTemp");
            yield return Frames();
            _notices.Clear();

            string path = Folder + "/a.txt";
            File.WriteAllText(path, "hello");
            AssetDatabase.ImportAsset(path);
            yield return Frames();

            Assert.AreEqual(1, _notices.Count);
            CollectionAssert.Contains(_notices[0].Imported, path);
        }

        [UnityTest]
        public IEnumerator Move_SendsOneNoticeWithOldAndNewPath()
        {
            string path = Folder + "/a.txt";
            yield return CreateFile(path);

            string newPath = Folder + "/b.txt";
            Assert.AreEqual(string.Empty, AssetDatabase.MoveAsset(path, newPath));
            yield return Frames();

            Assert.AreEqual(1, _notices.Count);
            CollectionAssert.Contains(_notices[0].MovedFrom, path);
            CollectionAssert.Contains(_notices[0].MovedTo, newPath);
        }

        [UnityTest]
        public IEnumerator Delete_SendsOneNoticeWithTheFile()
        {
            string path = Folder + "/a.txt";
            yield return CreateFile(path);

            Assert.IsTrue(AssetDatabase.DeleteAsset(path));
            yield return Frames();

            Assert.AreEqual(1, _notices.Count);
            CollectionAssert.Contains(_notices[0].Deleted, path);
        }

        [UnityTest]
        public IEnumerator Create_SendsImmediateEventsBeforeTheBatchedNotice()
        {
            AssetDatabase.CreateFolder("Assets", "ToolboxHubTestTemp");
            yield return Frames();
            _notices.Clear();

            string path = Folder + "/a.txt";
            List<string> order = new List<string>();
            List<string> single = new List<string>();
            List<string[]> many = new List<string[]>();
            System.Action<string> onOne = p => { single.Add(p); order.Add("one"); };
            System.Action<string[]> onMany = p => { many.Add(p); order.Add("many"); };
            System.Action<AssetChanges> onChanged = c => order.Add("changed");
            System.Action<AssetChanges> onBatch = c => order.Add("batch");
            AssetChangeHub.AssetImported += onOne;
            AssetChangeHub.AssetsImported += onMany;
            AssetChangeHub.AssetsChanged += onChanged;
            AssetChangeHub.Changed += onBatch;
            try
            {
                File.WriteAllText(path, "hello");
                AssetDatabase.ImportAsset(path);
                yield return Frames();
            }
            finally
            {
                AssetChangeHub.AssetImported -= onOne;
                AssetChangeHub.AssetsImported -= onMany;
                AssetChangeHub.AssetsChanged -= onChanged;
                AssetChangeHub.Changed -= onBatch;
            }

            CollectionAssert.Contains(single, path);
            Assert.IsTrue(many.Exists(m => System.Array.IndexOf(m, path) >= 0));
            CollectionAssert.AreEqual(new[] { "one", "many", "changed", "batch" }, order.GetRange(order.Count - 4, 4));
        }

        [UnityTest]
        public IEnumerator MoveAndDelete_SendTheirImmediateEvents()
        {
            string path = Folder + "/a.txt";
            yield return CreateFile(path);
            List<string> moved = new List<string>();
            List<string> deleted = new List<string>();
            System.Action<string[]> onMoved = p => moved.AddRange(p);
            System.Action<string[]> onDeleted = p => deleted.AddRange(p);
            AssetChangeHub.AssetsMoved += onMoved;
            AssetChangeHub.AssetsDeleted += onDeleted;
            try
            {
                string newPath = Folder + "/b.txt";
                Assert.AreEqual(string.Empty, AssetDatabase.MoveAsset(path, newPath));
                yield return Frames();
                Assert.IsTrue(AssetDatabase.DeleteAsset(newPath));
                yield return Frames();
                CollectionAssert.Contains(moved, newPath);
                CollectionAssert.Contains(deleted, newPath);
            }
            finally
            {
                AssetChangeHub.AssetsMoved -= onMoved;
                AssetChangeHub.AssetsDeleted -= onDeleted;
            }
        }

        [UnityTest]
        public IEnumerator SavingAScene_SendsSceneSavedOncePerPath()
        {
            AssetDatabase.CreateFolder("Assets", "ToolboxHubTestTemp");
            yield return Frames();
            List<string> scenes = new List<string>();
            System.Action<string> onScene = p => scenes.Add(p);
            AssetChangeHub.SceneSaved += onScene;
            try
            {
                string path = Folder + "/s.unity";
                UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Assert.IsTrue(EditorSceneManager.SaveScene(scene, path));
                yield return Frames();
                Assert.AreEqual(1, scenes.FindAll(s => s == path).Count);
            }
            finally
            {
                AssetChangeHub.SceneSaved -= onScene;
            }
        }
    }
}
