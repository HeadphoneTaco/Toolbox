#nullable enable
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;

namespace Toolbox.Tools.Tests.Editor
{
    public class EmptyFolderScannerTests
    {
        private const string Root = "Assets/_EmptyFolderScannerTest";
        private const string Sibling = "Assets/_EmptyFolderScannerOutside";

        [SetUp]
        public void SetUp()
        {
            CleanUp();
            AssetDatabase.CreateFolder("Assets", "_EmptyFolderScannerTest");
            AssetDatabase.CreateFolder("Assets", "_EmptyFolderScannerOutside");
        }

        [TearDown]
        public void CleanUp()
        {
            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.DeleteAsset(Sibling);
            AssetDatabase.Refresh();
        }

        private static void Folder(string parent, string name)
        {
            AssetDatabase.CreateFolder(parent, name);
        }

        [Test]
        public void NestedEmptyFolders_AreFoundDeepestFirst()
        {
            Folder(Root, "A");
            Folder(Root + "/A", "B");
            Folder(Root + "/A/B", "C");

            List<string> found = EmptyFolderScanner.FindEmptyFolders(Root);

            CollectionAssert.AreEqual(new[] { Root + "/A/B/C", Root + "/A/B", Root + "/A" }, found);
        }

        [Test]
        public void DeepestFirst_ShortDeepPathStillBeforeLongShallowPath()
        {
            Folder(Root, "LongShallowFolderName");
            Folder(Root, "x");
            Folder(Root + "/x", "y");

            List<string> found = EmptyFolderScanner.FindEmptyFolders(Root);

            Assert.AreEqual(Root + "/x/y", found[0]);
            Assert.Less(found.IndexOf(Root + "/x/y"), found.IndexOf(Root + "/x"));
        }

        [Test]
        public void FolderWithRealFile_IsKept_AndSoAreItsParents()
        {
            Folder(Root, "Keep");
            Folder(Root + "/Keep", "Inner");
            File.WriteAllText(Root + "/Keep/Inner/file.txt", "x");
            AssetDatabase.Refresh();
            Folder(Root, "Empty");

            List<string> found = EmptyFolderScanner.FindEmptyFolders(Root);

            CollectionAssert.AreEqual(new[] { Root + "/Empty" }, found);
        }

        [Test]
        public void FolderHoldingOnlyAnEmptySubfolder_IsDeleted()
        {
            Folder(Root, "Parent");
            Folder(Root + "/Parent", "Child");

            EmptyFolderResult result = EmptyFolderScanner.DeleteEmptyFolders(Root, AssetDatabase.DeleteAsset);

            CollectionAssert.AreEqual(new[] { Root + "/Parent/Child", Root + "/Parent" }, result.Deleted);
            Assert.IsFalse(Directory.Exists(Root + "/Parent"));
        }

        [Test]
        public void Delete_RemovesMetaFiles_AndNeverTouchesRootOrOutside()
        {
            Folder(Root, "Gone");
            Folder(Root + "/Gone", "Deeper");
            Folder(Sibling, "OutsideEmpty");

            EmptyFolderScanner.DeleteEmptyFolders(Root, AssetDatabase.DeleteAsset);

            Assert.IsFalse(Directory.Exists(Root + "/Gone"));
            Assert.IsFalse(File.Exists(Root + "/Gone.meta"));
            Assert.IsFalse(File.Exists(Root + "/Gone/Deeper.meta"));
            Assert.IsTrue(Directory.Exists(Root), "root is never deleted");
            Assert.IsTrue(Directory.Exists(Sibling + "/OutsideEmpty"), "outside folder untouched");
            Assert.IsTrue(File.Exists(Sibling + "/OutsideEmpty.meta"));
        }

        [Test]
        public void HiddenFolder_IsNotTreatedAsEmpty_AndKeepsParent()
        {
            Folder(Root, "Parent");
            Directory.CreateDirectory(Root + "/Parent/Hidden~");
            Directory.CreateDirectory(Root + "/Parent/.dot");

            CollectionAssert.IsEmpty(EmptyFolderScanner.FindEmptyFolders(Root));
        }

        [Test]
        public void OrphanMetaFile_IsARealFile_FolderKept()
        {
            Folder(Root, "Parent");
            File.WriteAllText(Root + "/Parent/Nothing.meta", "x");

            CollectionAssert.IsEmpty(EmptyFolderScanner.FindEmptyFolders(Root));
        }

        [Test]
        public void FailedDelete_IsReported_AndParentKept()
        {
            Folder(Root, "Parent");
            Folder(Root + "/Parent", "Child");

            EmptyFolderResult result = EmptyFolderScanner.DeleteEmptyFolders(Root, _ => false);

            CollectionAssert.IsEmpty(result.Deleted);
            CollectionAssert.AreEqual(new[] { Root + "/Parent/Child", Root + "/Parent" }, result.Failed);
            Assert.IsTrue(Directory.Exists(Root + "/Parent/Child"));
        }

        [Test]
        public void Cancel_StopsBeforeDeleting()
        {
            Folder(Root, "A");

            EmptyFolderResult result = EmptyFolderScanner.DeleteEmptyFolders(Root, AssetDatabase.DeleteAsset, (i, n, f) => true);

            Assert.IsTrue(result.Cancelled);
            Assert.IsTrue(Directory.Exists(Root + "/A"));
        }

        [Test]
        public void MissingRoot_FindsNothing()
        {
            CollectionAssert.IsEmpty(EmptyFolderScanner.FindEmptyFolders("Assets/_DoesNotExist"));
        }
    }
}
