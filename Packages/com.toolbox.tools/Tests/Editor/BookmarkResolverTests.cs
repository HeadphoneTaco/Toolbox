#nullable enable
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Tests.Editor
{
    public class BookmarkResolverTests
    {
        private const string TempFolder = "Assets/_ToolboxBookmarkTests";

        private readonly List<GameObject> _created = new List<GameObject>();
        private Object? _previousSelection;

        [SetUp]
        public void SetUp()
        {
            _previousSelection = Selection.activeObject;
            if (!AssetDatabase.IsValidFolder(TempFolder))
            {
                AssetDatabase.CreateFolder("Assets", "_ToolboxBookmarkTests");
            }
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _created)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
            Selection.activeObject = _previousSelection;
            AssetDatabase.DeleteAsset(TempFolder);
            AssetDatabase.Refresh();
        }

        [Test]
        public void Create_ForAsset_StoresTheGuid()
        {
            Object asset = MakeTextAsset("Asset.txt");
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));

            ObjectBookmark? bookmark = BookmarkResolver.Create(asset, out string? error);

            Assert.IsNull(error);
            Assert.AreEqual(ObjectBookmark.ForAsset(guid), bookmark);
        }

        [Test]
        public void Create_ForSceneObject_StoresTheHierarchyPath()
        {
            GameObject leaf = MakeHierarchy("BmRoot", "BmMid", "BmLeaf");

            ObjectBookmark? bookmark = BookmarkResolver.Create(leaf, out string? error);

            Assert.IsNull(error);
            Assert.AreEqual(ObjectBookmark.ForSceneObject("BmRoot/BmMid/BmLeaf", leaf.scene.path), bookmark, "the scene is saved with the path");
        }

        [Test]
        public void Create_ForSceneObjectThatIsNotAGameObject_ReturnsNullWithAReason()
        {
            Material material = new Material(Shader.Find("Hidden/InternalErrorShader"));
            try
            {
                ObjectBookmark? bookmark = BookmarkResolver.Create(material, out string? error);

                Assert.IsNull(bookmark);
                Assert.IsNotEmpty(error);
            }
            finally
            {
                Object.DestroyImmediate(material);
            }
        }

        [Test]
        public void Create_ForNull_ReturnsNullWithAReason()
        {
            Assert.IsNull(BookmarkResolver.Create(null, out string? error));
            Assert.IsNotEmpty(error);
        }

        [Test]
        public void ResolveSceneObject_FindsNestedObjectByPath()
        {
            GameObject leaf = MakeHierarchy("BmRoot", "BmMid", "BmLeaf");

            Assert.AreSame(leaf, BookmarkResolver.ResolveSceneObject("BmRoot/BmMid/BmLeaf"));
            Assert.AreSame(leaf.transform.parent.gameObject, BookmarkResolver.ResolveSceneObject("BmRoot/BmMid"));
            Assert.AreSame(leaf.transform.root.gameObject, BookmarkResolver.ResolveSceneObject("BmRoot"));
        }

        [Test]
        public void ResolveSceneObject_MissingPath_ReturnsNull()
        {
            MakeHierarchy("BmRoot", "BmMid", "BmLeaf");

            Assert.IsNull(BookmarkResolver.ResolveSceneObject("BmRoot/Nope"));
            Assert.IsNull(BookmarkResolver.ResolveSceneObject("BmRoot/BmMid/BmLeaf/Deeper"));
            Assert.IsNull(BookmarkResolver.ResolveSceneObject("BmRo"));
            Assert.IsNull(BookmarkResolver.ResolveSceneObject(string.Empty));
        }

        [Test]
        public void ResolveSceneObject_AfterAParentIsRenamed_NoLongerFindsTheObject()
        {
            // Known limitation kept from CoreUtils: a scene bookmark is the path, so renaming a parent breaks it.
            GameObject leaf = MakeHierarchy("BmRoot", "BmMid", "BmLeaf");
            ObjectBookmark bookmark = BookmarkResolver.Create(leaf, out _)!;

            leaf.transform.parent.name = "BmRenamed";

            Assert.IsFalse(BookmarkResolver.Exists(bookmark));
        }

        [Test]
        public void ResolveSceneObject_SiblingsWithTheSameName_FindsTheOneThatMatchesTheRestOfThePath()
        {
            GameObject root = MakeRoot("BmRoot");
            GameObject firstA = MakeChild(root, "BmA");
            GameObject secondA = MakeChild(root, "BmA");
            GameObject onlyInSecond = MakeChild(secondA, "BmDeep");

            Assert.AreSame(onlyInSecond, BookmarkResolver.ResolveSceneObject("BmRoot/BmA/BmDeep"));
            Assert.AreSame(firstA, BookmarkResolver.ResolveSceneObject("BmRoot/BmA"));
        }

        [Test]
        public void ResolveSceneObject_WithAnUnloadedSceneInTheHierarchy_DoesNotThrow()
        {
            // An additive scene can only be created when the open scene is saved, so start from a saved empty scene.
            string mainPath = TempFolder + "/Main.unity";
            string extraPath = TempFolder + "/Unloaded.unity";
            Scene main = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                Assert.IsTrue(EditorSceneManager.SaveScene(main, mainPath));
                GameObject leaf = MakeHierarchy("BmRoot", "BmLeaf");

                Scene extra = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                Assert.IsTrue(EditorSceneManager.SaveScene(extra, extraPath));
                EditorSceneManager.CloseScene(extra, false);
                Assert.IsFalse(extra.isLoaded, "setup: the extra scene should be open but unloaded");
                Assert.AreEqual(2, SceneManager.sceneCount, "setup: the unloaded scene should still be in the hierarchy");

                GameObject? found = null;
                Assert.DoesNotThrow(() => found = BookmarkResolver.ResolveSceneObject("BmRoot/BmLeaf"));
                Assert.AreSame(leaf, found);
                Assert.IsNull(BookmarkResolver.ResolveSceneObject("BmRoot/Nope"));
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void Create_ForSceneObject_StoresTheSceneAssetPath()
        {
            string path = TempFolder + "/Saved.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                GameObject leaf = MakeHierarchy("BmRoot", "BmLeaf");
                Assert.IsTrue(EditorSceneManager.SaveScene(scene, path));

                Assert.AreEqual(path, BookmarkResolver.Create(leaf, out _)!.ScenePath);
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void GetDisplayName_SceneObjectWithAScene_StartsWithTheSceneName()
        {
            Assert.AreEqual("New Scene/BmParent/BmChild", BookmarkResolver.GetDisplayName(ObjectBookmark.ForSceneObject("BmParent/BmChild", "Assets/New Scene.unity")));
            Assert.AreEqual("Deep/Folder/BmRoot", BookmarkResolver.GetDisplayName(ObjectBookmark.ForSceneObject("Folder/BmRoot", "Assets/Some Folder/Deep.unity")), "only the file name, not its folders, is shown");
        }

        [Test]
        public void GetDisplayName_SceneNeverSaved_StartsWithUntitled()
        {
            Assert.AreEqual("Untitled/BmRoot/BmLeaf", BookmarkResolver.GetDisplayName(ObjectBookmark.ForSceneObject("BmRoot/BmLeaf", string.Empty)));
        }

        [Test]
        public void GetDisplayName_SceneObjectWithNoScene_ShowsThePathAlone()
        {
            Assert.AreEqual("BmRoot/BmLeaf", BookmarkResolver.GetDisplayName(ObjectBookmark.ForSceneObject("BmRoot/BmLeaf")));
        }

        [Test]
        public void ResolveSceneObject_NoSceneGiven_StillFindsTheObjectInAnyLoadedScene()
        {
            GameObject leaf = MakeHierarchy("BmRoot", "BmLeaf");

            Assert.AreSame(leaf, BookmarkResolver.ResolveSceneObject("BmRoot/BmLeaf"));
            Assert.IsTrue(BookmarkResolver.Exists(ObjectBookmark.ForSceneObject("BmRoot/BmLeaf")));
        }

        [Test]
        public void ResolveSceneObject_SamePathInTwoLoadedScenes_ResolvesToTheBookmarksOwnScene()
        {
            string firstPath = TempFolder + "/First.unity";
            string secondPath = TempFolder + "/Second.unity";
            Scene first = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                GameObject inFirst = MakeHierarchy("BmRoot", "BmLeaf");
                Assert.IsTrue(EditorSceneManager.SaveScene(first, firstPath));
                Scene second = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                GameObject inSecond = MakeHierarchy("BmRoot", "BmLeaf");
                SceneManager.MoveGameObjectToScene(inSecond.transform.root.gameObject, second);
                Assert.IsTrue(EditorSceneManager.SaveScene(second, secondPath));

                Assert.AreSame(inFirst, BookmarkResolver.ResolveSceneObject("BmRoot/BmLeaf", firstPath));
                Assert.AreSame(inSecond, BookmarkResolver.ResolveSceneObject("BmRoot/BmLeaf", secondPath));

                Selection.activeObject = null;
                Assert.IsTrue(BookmarkResolver.Select(ObjectBookmark.ForSceneObject("BmRoot/BmLeaf", secondPath)));
                Assert.AreSame(inSecond, Selection.activeObject);
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void Exists_BookmarkWhoseSceneIsNotLoaded_IsMissingEvenWhenAnotherSceneHasThePath()
        {
            GameObject leaf = MakeHierarchy("BmRoot", "BmLeaf");
            Assert.IsNotNull(leaf);

            ObjectBookmark bookmark = ObjectBookmark.ForSceneObject("BmRoot/BmLeaf", TempFolder + "/NotLoaded.unity");

            Assert.IsFalse(BookmarkResolver.Exists(bookmark));
            Assert.IsFalse(BookmarkResolver.Select(bookmark));
        }

        [Test]
        public void CanOpenScene_OnlyForASceneBookmarkWhoseSceneFileExists()
        {
            string path = TempFolder + "/Openable.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                Assert.IsTrue(EditorSceneManager.SaveScene(scene, path));
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                Assert.IsTrue(BookmarkResolver.CanOpenScene(ObjectBookmark.ForSceneObject("BmRoot", path)), "a saved scene that is not loaded can be opened");
                Assert.IsFalse(BookmarkResolver.CanOpenScene(ObjectBookmark.ForSceneObject("BmRoot")), "an older bookmark has no scene to open");
                Assert.IsFalse(BookmarkResolver.CanOpenScene(ObjectBookmark.ForSceneObject("BmRoot", string.Empty)), "a never-saved scene has no file");
                Assert.IsFalse(BookmarkResolver.CanOpenScene(ObjectBookmark.ForSceneObject("BmRoot", TempFolder + "/Gone.unity")), "a deleted scene file cannot be opened");
                Assert.IsFalse(BookmarkResolver.CanOpenScene(ObjectBookmark.ForAsset(AssetDatabase.AssetPathToGUID(path))), "asset rows use OpenAsset");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void OpenScene_SceneNotLoaded_OpensItSoTheBookmarkResolves()
        {
            string path = TempFolder + "/ToOpen.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                MakeHierarchy("BmRoot", "BmLeaf");
                Assert.IsTrue(EditorSceneManager.SaveScene(scene, path));
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ObjectBookmark bookmark = ObjectBookmark.ForSceneObject("BmRoot/BmLeaf", path);
                Assert.IsFalse(BookmarkResolver.Exists(bookmark), "the scene starts unloaded");

                Assert.IsTrue(BookmarkResolver.OpenScene(bookmark));

                Assert.AreEqual(path, SceneManager.GetActiveScene().path);
                Assert.IsTrue(BookmarkResolver.Exists(bookmark), "the bookmark resolves once its scene is open");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void OpenScene_NoSceneFile_ReturnsFalseAndKeepsTheOpenScene()
        {
            Scene before = SceneManager.GetActiveScene();

            Assert.IsFalse(BookmarkResolver.OpenScene(ObjectBookmark.ForSceneObject("BmRoot")));
            Assert.IsFalse(BookmarkResolver.OpenScene(ObjectBookmark.ForSceneObject("BmRoot", string.Empty)));
            Assert.IsFalse(BookmarkResolver.OpenScene(ObjectBookmark.ForSceneObject("BmRoot", TempFolder + "/Gone.unity")));
            Assert.AreEqual(before, SceneManager.GetActiveScene());
        }

        [Test]
        public void ResolveAssetPath_FollowsTheAssetWhenItIsMoved()
        {
            Object asset = MakeTextAsset("Before.txt");
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));

            Assert.AreEqual(TempFolder + "/Before.txt", BookmarkResolver.ResolveAssetPath(guid));
            Assert.AreEqual(string.Empty, AssetDatabase.MoveAsset(TempFolder + "/Before.txt", TempFolder + "/After.txt"));

            Assert.AreEqual(TempFolder + "/After.txt", BookmarkResolver.ResolveAssetPath(guid));
        }

        [Test]
        public void ResolveAssetPath_DeletedOrEmptyGuid_ReturnsEmpty()
        {
            Object asset = MakeTextAsset("Gone.txt");
            string path = AssetDatabase.GetAssetPath(asset);
            string guid = AssetDatabase.AssetPathToGUID(path);
            Assert.IsTrue(AssetDatabase.DeleteAsset(path), "setup: the asset should delete");
            AssetDatabase.Refresh();
            Assert.IsFalse(File.Exists(path), "setup: the file should be gone from disk");

            Assert.AreEqual(string.Empty, BookmarkResolver.ResolveAssetPath(guid), "deleted asset " + guid + " resolved to " + AssetDatabase.GUIDToAssetPath(guid));
            Assert.AreEqual(string.Empty, BookmarkResolver.ResolveAssetPath(string.Empty));
        }

        [Test]
        public void GetDisplayName_ShowsPathsAndMissingAssets()
        {
            Object asset = MakeTextAsset("Named.txt");
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));

            Assert.AreEqual(TempFolder + "/Named.txt", BookmarkResolver.GetDisplayName(ObjectBookmark.ForAsset(guid)));
            Assert.AreEqual("A/B", BookmarkResolver.GetDisplayName(ObjectBookmark.ForSceneObject("A/B")));
            Assert.AreEqual("Missing: 0123456...", BookmarkResolver.GetDisplayName(ObjectBookmark.ForAsset("0123456789abcdef0123456789abcdef")));
        }

        [Test]
        public void GetDisplayName_MissingAssetWithAShortGuid_DoesNotThrow()
        {
            // CoreUtils called Substring(0, 7) on the GUID, which threw for a hand-edited or corrupt short value.
            string name = string.Empty;
            Assert.DoesNotThrow(() => name = BookmarkResolver.GetDisplayName(ObjectBookmark.ForAsset("abc")));
            Assert.AreEqual("Missing: abc...", name);
        }

        [Test]
        public void Select_Asset_SelectsItAndReturnsTrue()
        {
            Object asset = MakeTextAsset("Pick.txt");
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));
            Selection.activeObject = null;

            Assert.IsTrue(BookmarkResolver.Select(ObjectBookmark.ForAsset(guid)));
            Assert.AreSame(asset, Selection.activeObject);
        }

        [Test]
        public void Select_SceneObject_SelectsIt()
        {
            GameObject leaf = MakeHierarchy("BmRoot", "BmLeaf");
            Selection.activeObject = null;

            Assert.IsTrue(BookmarkResolver.Select(ObjectBookmark.ForSceneObject("BmRoot/BmLeaf")));
            Assert.AreSame(leaf, Selection.activeObject);
        }

        [Test]
        public void Select_MissingTargets_ReturnFalseAndLeaveTheSelection()
        {
            GameObject keep = MakeRoot("BmKeep");
            Selection.activeObject = keep;

            Assert.IsFalse(BookmarkResolver.Select(ObjectBookmark.ForSceneObject("BmNope")));
            Assert.IsFalse(BookmarkResolver.Select(ObjectBookmark.ForAsset("0123456789abcdef0123456789abcdef")));
            Assert.AreSame(keep, Selection.activeObject);
        }

        [Test]
        public void OpenAsset_SceneBookmarkOrMissingAsset_ReturnsFalse()
        {
            Assert.IsFalse(BookmarkResolver.OpenAsset(ObjectBookmark.ForSceneObject("BmRoot")));
            Assert.IsFalse(BookmarkResolver.OpenAsset(ObjectBookmark.ForAsset("0123456789abcdef0123456789abcdef")));
        }

        private static Object MakeTextAsset(string fileName)
        {
            string path = TempFolder + "/" + fileName;
            File.WriteAllText(path, "bookmark test");
            AssetDatabase.ImportAsset(path);
            Object asset = AssetDatabase.LoadMainAssetAtPath(path);
            Assert.IsNotNull(asset, "setup: asset should import");
            return asset;
        }

        private GameObject MakeRoot(string name)
        {
            GameObject go = new GameObject(name);
            _created.Add(go);
            return go;
        }

        private GameObject MakeChild(GameObject parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform);
            return go;
        }

        private GameObject MakeHierarchy(params string[] names)
        {
            GameObject current = MakeRoot(names[0]);
            for (int i = 1; i < names.Length; i++)
            {
                current = MakeChild(current, names[i]);
            }

            return current;
        }
    }
}
