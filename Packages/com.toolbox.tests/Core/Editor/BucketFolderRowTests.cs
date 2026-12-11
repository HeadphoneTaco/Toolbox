using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>An empty Folder row in an asset bucket's Inspector reads "(no folder)" with a tooltip, never "&lt;null&gt;".</summary>
    public class BucketFolderRowTests
    {
        private const string Root = "Assets/_BucketFolderRowTests";

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.CreateFolder("Assets", "_BucketFolderRowTests");
            AssetDatabase.CreateFolder(Root, "Source");
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.Refresh();
        }

        private static Label[] LocationLabels(ScriptableObject bucket)
        {
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(bucket);
            try
            {
                return editor.CreateInspectorGUI().Query<Label>("FolderLocation").ToList().ToArray();
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }
        }

        private static void AssertEmptyRow(Label[] labels)
        {
            Assert.AreEqual(1, labels.Length);
            Assert.AreEqual("(no folder)", labels[0].text);
            Assert.AreEqual("Drag a folder from the Project window onto this field.", labels[0].tooltip);
            Assert.IsFalse(labels[0].enabledSelf);
        }

        [Test]
        public void EmptyRowOfTextAssetBucketShowsNoFolderHint()
        {
            TextAssetBucket bucket = ScriptableObject.CreateInstance<TextAssetBucket>();
            try
            {
                AssertEmptyRow(LocationLabels(bucket));
            }
            finally
            {
                Object.DestroyImmediate(bucket);
            }
        }

        [Test]
        public void EmptyRowOfPrefabReferenceBucketShowsNoFolderHint()
        {
            PrefabReferenceBucket bucket = ScriptableObject.CreateInstance<PrefabReferenceBucket>();
            try
            {
                AssertEmptyRow(LocationLabels(bucket));
            }
            finally
            {
                Object.DestroyImmediate(bucket);
            }
        }

        [Test]
        public void FolderOfNullReturnsEmptyString()
        {
            Assert.AreEqual("", Core.Editor.BucketInspectorBuilder.FolderOf(null));
        }

        [TestCase("Assets/NoFolderCheck", "")]
        [TestCase("Assets/Text.txt", "")]
        [TestCase("Assets/Sub/NoFolderCheck", "Sub")]
        [TestCase("Assets/Sub/Deeper/Text.txt", "Sub/Deeper")]
        [TestCase("Assets/AssetsLike/Text.txt", "AssetsLike")]
        [TestCase("Packages/com.example/Text.txt", "Packages/com.example")]
        public void FolderOfDropsTheAssetsRoot(string path, string expected)
        {
            Assert.AreEqual(expected, Core.Editor.BucketInspectorBuilder.FolderOf(path));
        }

        [Test]
        public void FilledRowShowsTheFolderLocationWithNoHint()
        {
            TextAssetBucket bucket = ScriptableObject.CreateInstance<TextAssetBucket>();
            try
            {
                bucket.EDITOR_Sources.Clear();
                bucket.EDITOR_Sources.Add(AssetDatabase.LoadAssetAtPath<Object>(Root + "/Source"));
                Label label = LocationLabels(bucket).Single();
                // FolderOf shows the folder's parent location, as before this change.
                Assert.AreEqual("_BucketFolderRowTests", label.text);
                Assert.AreEqual("", label.tooltip);
                Assert.IsTrue(label.enabledSelf);
            }
            finally
            {
                Object.DestroyImmediate(bucket);
            }
        }
    }
}
