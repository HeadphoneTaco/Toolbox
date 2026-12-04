using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Toolbox.Tools.Tests.Editor
{
    public class LightingSceneNameTests
    {
        private const string Folder = "Assets/_LightingSceneNameTests";

        [SetUp]
        public void SetUp()
        {
            LightingClipboard.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            LightingClipboard.Clear();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.DeleteAsset(Folder);
            }
        }

        [Test]
        public void Copied_NamedScene_NamesIt()
        {
            Assert.AreEqual("Copied lighting settings from LightA", LightingMessages.Copied("LightA"));
        }

        [Test]
        public void Pasted_NamedScenes_NamesSourceAndTarget()
        {
            Assert.AreEqual(
                "Pasted lighting settings from LightA into LightB",
                LightingMessages.Pasted("LightA", "LightB"));
        }

        [Test]
        public void Messages_UnsavedScene_UseUntitled()
        {
            Assert.AreEqual("Copied lighting settings from Untitled", LightingMessages.Copied(string.Empty));
            Assert.AreEqual("Copied lighting settings from Untitled", LightingMessages.Copied(null));
            Assert.AreEqual(
                "Pasted lighting settings from Untitled into Untitled",
                LightingMessages.Pasted(string.Empty, string.Empty));
        }

        [Test]
        public void CopyThenPaste_AcrossTwoSavedScenes_RemembersSourceNameAndCopiesSettings()
        {
            AssetDatabase.CreateFolder("Assets", "_LightingSceneNameTests");

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fogDensity = 0.321f;
            Assert.IsTrue(EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Folder + "/LightA.unity"));
            LightingClipboard.Copy();
            Assert.AreEqual("LightA", LightingClipboard.SourceSceneName);

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fogDensity = 0.01f;
            Assert.IsTrue(EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Folder + "/LightB.unity"));

            Assert.IsTrue(LightingClipboard.Paste());

            Assert.AreEqual(0.321f, RenderSettings.fogDensity, 0.0001f);
            Assert.AreEqual("LightA", LightingClipboard.SourceSceneName);
            Assert.AreEqual("LightB", LightingClipboard.ActiveSceneName);
            Assert.AreEqual(
                "Pasted lighting settings from LightA into LightB",
                LightingMessages.Pasted(LightingClipboard.SourceSceneName, LightingClipboard.ActiveSceneName));
        }

        [Test]
        public void Copy_UnsavedScene_RemembersEmptyName()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LightingClipboard.Copy();
            Assert.AreEqual(string.Empty, LightingClipboard.SourceSceneName);
        }
    }
}
