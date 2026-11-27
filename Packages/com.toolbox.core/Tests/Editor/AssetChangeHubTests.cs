#nullable enable
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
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
    }
}
