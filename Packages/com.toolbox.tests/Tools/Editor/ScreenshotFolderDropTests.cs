#nullable enable
using NUnit.Framework;
using Toolbox.Tools.Editor;

namespace Toolbox.Tools.Tests.Editor
{
    public class ScreenshotFolderDropTests
    {
        private static bool IsFolder(string path)
        {
            return path == "Assets/ShotCheck" || path == "C:/Users/me/Shots" || path == "Assets/Other";
        }

        [Test]
        public void ProjectFolder_IsKeptAsAssetsPath()
        {
            Assert.AreEqual("Assets/ShotCheck", ScreenshotFolderDrop.Resolve(new[] { "Assets/ShotCheck" }, IsFolder));
        }

        [Test]
        public void ExplorerFolder_BackslashesBecomeForwardSlashes()
        {
            Assert.AreEqual("C:/Users/me/Shots", ScreenshotFolderDrop.Resolve(new[] { "C:\\Users\\me\\Shots" }, IsFolder));
        }

        [Test]
        public void TrailingSlash_IsRemoved()
        {
            Assert.AreEqual("Assets/ShotCheck", ScreenshotFolderDrop.Resolve(new[] { "Assets/ShotCheck/" }, IsFolder));
        }

        [Test]
        public void File_IsRefused()
        {
            Assert.IsNull(ScreenshotFolderDrop.Resolve(new[] { "Assets/Readme.txt" }, IsFolder));
        }

        [Test]
        public void SeveralItems_AreRefusedEvenWhenAllFolders()
        {
            Assert.IsNull(ScreenshotFolderDrop.Resolve(new[] { "Assets/ShotCheck", "Assets/Other" }, IsFolder));
        }

        [Test]
        public void EmptyDrop_IsRefused()
        {
            Assert.IsNull(ScreenshotFolderDrop.Resolve(new string[0], IsFolder));
            Assert.IsNull(ScreenshotFolderDrop.Resolve(null, IsFolder));
            Assert.IsNull(ScreenshotFolderDrop.Resolve(new[] { "" }, IsFolder));
        }
    }
}
