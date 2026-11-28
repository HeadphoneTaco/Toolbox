#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    public class PrefabCommandsTests : SceneCommandTestBase
    {
        private static List<GameObject?> G(params GameObject[] gos)
        {
            return gos.Select(g => (GameObject?)g).ToList();
        }

        [Test]
        public void IsInstance_TrueForInstanceAndItsChildren_FalseForPlainAndAsset()
        {
            GameObject instance = MakePrefabInstance();
            Assert.IsTrue(PrefabCommands.IsInstance(instance));
            Assert.IsTrue(PrefabCommands.IsInstance(instance.transform.Find("Child").gameObject));
            Assert.IsFalse(PrefabCommands.IsInstance(Make("Plain")));
            Assert.IsFalse(PrefabCommands.IsInstance(LoadPrefabAsset()));
            Assert.IsFalse(PrefabCommands.IsInstance(null));
        }

        [Test]
        public void Apply_WritesTheInstanceOverridesIntoThePrefabAsset()
        {
            GameObject instance = MakePrefabInstance();
            instance.GetComponent<BoxCollider>().size = new Vector3(3, 4, 5);
            Assert.AreEqual(Vector3.one, LoadPrefabAsset().GetComponent<BoxCollider>().size);

            List<string> applied = PrefabCommands.Apply(G(instance.transform.Find("Child").gameObject, instance));

            Assert.AreEqual(1, applied.Count, "the instance is applied once however many of its objects are selected");
            Assert.AreEqual("Assets/ToolboxSceneCommandsTestPrefab.prefab", applied[0]);
            Assert.AreEqual(new Vector3(3, 4, 5), LoadPrefabAsset().GetComponent<BoxCollider>().size);
        }

        [Test]
        public void Apply_SkipsObjectsThatAreNotInstances()
        {
            Assert.AreEqual(0, PrefabCommands.Apply(G(Make("Plain"))).Count);
        }

        [Test]
        public void Revert_RestoresOverridesButKeepsTheRootTransform()
        {
            GameObject instance = MakePrefabInstance();
            instance.GetComponent<BoxCollider>().size = new Vector3(3, 4, 5);
            instance.transform.position = new Vector3(8, 0, 0);
            instance.transform.localScale = new Vector3(2, 2, 2);

            int count = PrefabCommands.Revert(G(instance));

            Assert.AreEqual(1, count);
            Assert.AreEqual(Vector3.one, instance.GetComponent<BoxCollider>().size);
            AssertNear(new Vector3(8, 0, 0), instance.transform.position);
            AssertNear(new Vector3(2, 2, 2), instance.transform.localScale);
        }

        [Test]
        public void Revert_OfAChildRevertsTheWholeInstance()
        {
            GameObject instance = MakePrefabInstance();
            instance.GetComponent<BoxCollider>().size = new Vector3(3, 4, 5);

            PrefabCommands.Revert(G(instance.transform.Find("Child").gameObject));

            Assert.AreEqual(Vector3.one, instance.GetComponent<BoxCollider>().size);
        }

        [Test]
        public void Revert_IsOneUndoStep()
        {
            GameObject instance = MakePrefabInstance();
            instance.GetComponent<BoxCollider>().size = new Vector3(3, 4, 5);
            Undo.IncrementCurrentGroup();

            PrefabCommands.Revert(G(instance));
            Undo.PerformUndo();

            Assert.AreEqual(new Vector3(3, 4, 5), instance.GetComponent<BoxCollider>().size);
        }

        [Test]
        public void BreakInstances_MakesPlainObjectsInPlaceAndKeepsThem()
        {
            GameObject parent = Make("Parent");
            Make("Before", Vector3.zero, parent.transform);
            GameObject instance = MakePrefabInstance();
            instance.transform.SetParent(parent.transform, false);
            instance.SetActive(false);
            string name = instance.name;
            Make("After", Vector3.zero, parent.transform);

            List<GameObject> broken = PrefabCommands.BreakInstances(G(instance.transform.Find("Child").gameObject));

            Assert.AreEqual(1, broken.Count);
            Assert.AreSame(instance, broken[0]);
            Assert.IsFalse(PrefabUtility.IsPartOfPrefabInstance(instance));
            Assert.IsFalse(PrefabUtility.IsPartOfPrefabInstance(instance.transform.Find("Child")));
            Assert.AreEqual(1, instance.transform.GetSiblingIndex());
            Assert.AreEqual(name, instance.name);
            Assert.IsFalse(instance.activeSelf);
        }

        [Test]
        public void BreakInstances_IsOneUndoStep()
        {
            GameObject instance = MakePrefabInstance();
            Undo.IncrementCurrentGroup();

            PrefabCommands.BreakInstances(G(instance));
            Undo.PerformUndo();

            Assert.IsTrue(PrefabUtility.IsPartOfPrefabInstance(instance));
        }

        [Test]
        public void FindSourcePrefab_ReturnsTheAssetForAnInstanceAndNullOtherwise()
        {
            GameObject instance = MakePrefabInstance();
            Assert.AreSame(LoadPrefabAsset(), PrefabCommands.FindSourcePrefab(instance));
            Assert.IsNull(PrefabCommands.FindSourcePrefab(Make("Plain")));
            Assert.IsNull(PrefabCommands.FindSourcePrefab(null));
        }

        [Test]
        public void ResetTransformOverrides_RevertsActiveAndInactiveChildrenOnly()
        {
            GameObject instance = MakePrefabInstance();
            Transform child = instance.transform.Find("Child");
            Transform hidden = instance.transform.Find("Hidden");
            child.localPosition = new Vector3(5, 5, 5);
            hidden.localPosition = new Vector3(6, 6, 6);
            instance.GetComponent<BoxCollider>().size = new Vector3(3, 3, 3);
            instance.transform.position = new Vector3(8, 0, 0);
            // Edits made by script are only recorded as overrides when asked; inspector edits are recorded for you.
            PrefabUtility.RecordPrefabInstancePropertyModifications(child);
            PrefabUtility.RecordPrefabInstancePropertyModifications(hidden);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.GetComponent<BoxCollider>());

            int count = PrefabCommands.ResetTransformOverrides(new List<Transform?> { instance.transform, child });

            Assert.AreEqual(3, count, "root, Child and Hidden, each once");
            AssertNear(Vector3.zero, instance.transform.position, "root override reverted");
            AssertNear(new Vector3(1, 0, 0), child.localPosition);
            AssertNear(new Vector3(0, 1, 0), hidden.localPosition, "inactive child is reset too");
            Assert.AreEqual(new Vector3(3, 3, 3), instance.GetComponent<BoxCollider>().size, "non-transform overrides stay");
        }

        [Test]
        public void ResetTransformOverrides_SkipsPlainObjects()
        {
            Assert.AreEqual(0, PrefabCommands.ResetTransformOverrides(new List<Transform?> { Make("Plain").transform }));
        }

        [Test]
        public void SaveProject_ReturnsTheFolderAboveAssets()
        {
            string root = ProjectCommands.SaveProject();
            Assert.IsTrue(Directory.Exists(Path.Combine(root, "Assets")), root);
        }

        [Test]
        public void MenuItems_AllUseTheConstantsUnderTheRoot()
        {
            System.Type menu = typeof(SceneCommands).Assembly.GetType("Toolbox.Tools.Editor.SceneCommandMenu")!;
            List<string> paths = menu
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                .SelectMany(m => m.GetCustomAttributes<MenuItem>())
                .Select(a => a.menuItem)
                .ToList();

            Assert.AreEqual(11 * 2 - 1, paths.Count, "ten commands with a validator, plus Save without one");
            string[] constants = typeof(ToolsMenuPaths)
                .GetFields(BindingFlags.Static | BindingFlags.Public)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string) && f.Name != "Root")
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToArray();
            Assert.AreEqual(11, constants.Length);
            foreach (string path in paths)
            {
                Assert.Contains(path, constants);
                StringAssert.StartsWith("Tools/Toolbox/", path);
            }
        }
    }
}
