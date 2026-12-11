#nullable enable
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class FileUtilsTests
    {
        private string _root = "";

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ToolboxFileUtilsTests_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, true);
            }
        }

        [Test]
        public void CleanPath_ConvertsBackslashes()
        {
            Assert.AreEqual("a/b/c.txt", FileUtils.CleanPath(@"a\b\c.txt"));
            Assert.AreEqual("a/b", FileUtils.CleanPath("a/b"));
        }

        [Test]
        public void CreateFoldersFor_MakesTheParentFolders()
        {
            string file = Path.Combine(_root, "one", "two", "file.txt");
            FileUtils.CreateFoldersFor(file);
            Assert.IsTrue(Directory.Exists(Path.Combine(_root, "one", "two")));
            Assert.IsFalse(File.Exists(file));
        }

        [Test]
        public void CreateFoldersFor_EmptyPath_Warns()
        {
            LogAssert.Expect(LogType.Warning, "Can't make a directory for an empty path.");
            FileUtils.CreateFoldersFor("");
        }

        [Test]
        public void WriteAllText_CreatesFoldersAndWritesContents()
        {
            string file = Path.Combine(_root, "deep", "er", "out.txt");
            FileUtils.WriteAllText(file, "hello");
            Assert.AreEqual("hello", File.ReadAllText(file));
        }

        [Test]
        public void GetFilesByExtensions_SplitsOnCommasAndSemicolons()
        {
            Touch("a.txt");
            Touch("b.log");
            Touch("c.png");
            DirectoryInfo dir = new DirectoryInfo(_root);

            string[] names = dir.GetFilesByExtensions("*.txt, *.log;*.txt").Select(f => f.Name).OrderBy(n => n).ToArray();

            CollectionAssert.AreEqual(new[] { "a.txt", "b.log" }, names);
        }

        [Test]
        public void GetFilesByExtensions_WildcardOrNull_ReturnsEverything()
        {
            Touch("a.txt");
            Touch("b.png");
            DirectoryInfo dir = new DirectoryInfo(_root);

            Assert.AreEqual(2, dir.GetFilesByExtensions(null).Count());
            Assert.AreEqual(2, dir.GetFilesByExtensions("*").Count());
            Assert.AreEqual(2, dir.GetFilesByExtensions("*.*").Count());
        }

        [Test]
        public void GetFilesByExtensions_AllDirectories_FindsNestedFiles()
        {
            Touch("a.txt");
            Touch(Path.Combine("sub", "b.txt"));
            DirectoryInfo dir = new DirectoryInfo(_root);

            Assert.AreEqual(1, dir.GetFilesByExtensions("*.txt").Count());
            Assert.AreEqual(2, dir.GetFilesByExtensions("*.txt", SearchOption.AllDirectories).Count());
        }

        [Test]
        public void GetRelativePath_FromFolderAndFromFile()
        {
            string file = Path.Combine(_root, "sub", "file.txt");
            string sibling = Path.Combine(_root, "other.txt");

            Assert.AreEqual("sub" + Path.DirectorySeparatorChar + "file.txt", UnityUtils.GetRelativePath(_root, file));
            Assert.AreEqual("sub" + Path.DirectorySeparatorChar + "file.txt", UnityUtils.GetRelativePath(sibling, file));
        }

        [Test]
        public void GetRelativePath_EmptyArgument_ReturnsNull()
        {
            Assert.IsNull(UnityUtils.GetRelativePath("", "x"));
            Assert.IsNull(UnityUtils.GetRelativePath("x", null));
        }

        private void Touch(string relativePath)
        {
            string full = Path.Combine(_root, relativePath);
            FileUtils.CreateFoldersFor(full);
            File.WriteAllText(full, "x");
        }
    }
}
