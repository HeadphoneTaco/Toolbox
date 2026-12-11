#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Tools.Tests.Editor
{
    public class PrefabInstanceReplacerTests
    {
        private const string Folder = "Assets/ToolboxTmpReplacePrefab";
        private const string PrefabPath = Folder + "/TmpReplacement.prefab";

        private GameObject _prefab = null!;
        private readonly List<GameObject> _made = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.CreateFolder("Assets", "ToolboxTmpReplacePrefab");
            GameObject source = new GameObject("TmpReplacement");
            source.transform.localScale = new Vector3(9f, 9f, 9f);
            source.transform.localPosition = new Vector3(5f, 5f, 5f);
            _prefab = PrefabUtility.SaveAsPrefabAsset(source, PrefabPath);
            Object.DestroyImmediate(source);
            Undo.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            Undo.ClearAll();
            foreach (GameObject go in _made)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _made.Clear();
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go != null && go.name == "TmpReplacement")
                {
                    Object.DestroyImmediate(go);
                }
            }

            AssetDatabase.DeleteAsset(Folder);
        }

        private GameObject Make(string name, Transform? parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            _made.Add(go);
            return go;
        }

        private static void SetLocal(GameObject go, Vector3 pos, Vector3 euler, Vector3 scale)
        {
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
        }

        private static void AssertSameRotation(Quaternion expected, Quaternion actual)
        {
            Assert.Less(Quaternion.Angle(expected, actual), 0.01f);
        }

        private static void AssertSameLocal(Transform expected, Transform actual)
        {
            Assert.AreEqual(expected.localPosition, actual.localPosition);
            AssertSameRotation(expected.localRotation, actual.localRotation);
            Assert.AreEqual(expected.localScale, actual.localScale);
        }

        [Test]
        public void Replace_KeepsLocalTransformOfRootObject()
        {
            GameObject target = Make("Target");
            SetLocal(target, new Vector3(1, 2, 3), new Vector3(10, 20, 30), new Vector3(2, 3, 4));
            Vector3 pos = target.transform.localPosition;
            Quaternion rot = target.transform.localRotation;
            Vector3 scale = target.transform.localScale;

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(pos, result[0].transform.localPosition);
            AssertSameRotation(rot, result[0].transform.localRotation);
            Assert.AreEqual(scale, result[0].transform.localScale);
            _made.Add(result[0]);
        }

        [Test]
        public void Replace_KeepsParentSiblingIndexAndLocalTransform()
        {
            GameObject parent = Make("Parent");
            parent.transform.position = new Vector3(100, 0, 0);
            Make("First", parent.transform);
            GameObject target = Make("Target", parent.transform);
            Make("Third", parent.transform);
            SetLocal(target, new Vector3(1, 2, 3), new Vector3(0, 45, 0), new Vector3(2, 2, 2));
            Vector3 pos = target.transform.localPosition;
            Quaternion rot = target.transform.localRotation;

            GameObject instance = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true)[0];

            Assert.AreSame(parent.transform, instance.transform.parent);
            Assert.AreEqual(1, instance.transform.GetSiblingIndex());
            Assert.AreEqual(3, parent.transform.childCount);
            Assert.AreEqual("Third", parent.transform.GetChild(2).name);
            Assert.AreEqual(pos, instance.transform.localPosition);
            AssertSameRotation(rot, instance.transform.localRotation);
            Assert.AreEqual(new Vector3(2, 2, 2), instance.transform.localScale);
        }

        [Test]
        public void Replace_KeepsOrderOfSeveralTargets()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);
            Make("C", parent.transform);

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { a, b }, true);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(3, parent.transform.childCount);
            Assert.AreSame(result[0], parent.transform.GetChild(0).gameObject);
            Assert.AreSame(result[1], parent.transform.GetChild(1).gameObject);
            Assert.AreEqual("C", parent.transform.GetChild(2).name);
        }

        [Test]
        public void Replace_DestroysOriginalsAndNamesInstanceAfterPrefab()
        {
            GameObject target = Make("MyOriginalName");

            GameObject instance = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true)[0];

            Assert.IsTrue(target == null, "original should be destroyed");
            Assert.AreEqual("TmpReplacement", instance.name);
            Assert.AreSame(_prefab, PrefabUtility.GetCorrespondingObjectFromSource(instance));
        }

        [Test]
        public void Append_KeepsOriginalAndPlacesInstanceJustAfterIt()
        {
            GameObject parent = Make("Parent");
            GameObject target = Make("Target", parent.transform);
            Make("Next", parent.transform);
            SetLocal(target, new Vector3(4, 5, 6), new Vector3(0, 0, 90), new Vector3(3, 3, 3));
            // Taken before the alive check: testing target for null leaves it maybe-null to the compiler (CS8602).
            Transform targetTransform = target.transform;

            GameObject instance = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, false)[0];

            Assert.IsTrue(target, "the original should be kept");
            Assert.AreEqual(0, targetTransform.GetSiblingIndex());
            Assert.AreEqual(1, instance.transform.GetSiblingIndex());
            Assert.AreEqual("Next", parent.transform.GetChild(2).name);
            AssertSameLocal(targetTransform, instance.transform);
        }

        [Test]
        public void Replace_IsOneUndoStepThatRestoresOriginals()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);
            Make("C", parent.transform);
            SetLocal(a, new Vector3(1, 1, 1), Vector3.zero, Vector3.one);
            SetLocal(b, new Vector3(2, 2, 2), Vector3.zero, new Vector3(2, 2, 2));

            PrefabInstanceReplacer.Replace(_prefab, new[] { a, b }, true);
            Assert.AreEqual(3, parent.transform.childCount);
            Assert.AreEqual("TmpReplacement", parent.transform.GetChild(0).name);

            Undo.PerformUndo();

            Assert.AreEqual(3, parent.transform.childCount);
            Assert.AreEqual("A", parent.transform.GetChild(0).name);
            Assert.AreEqual("B", parent.transform.GetChild(1).name);
            Assert.AreEqual("C", parent.transform.GetChild(2).name);
            Assert.AreEqual(new Vector3(1, 1, 1), parent.transform.GetChild(0).localPosition);
            Assert.AreEqual(new Vector3(2, 2, 2), parent.transform.GetChild(1).localScale);
        }

        [Test]
        public void Append_IsOneUndoStep()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);

            PrefabInstanceReplacer.Replace(_prefab, new[] { a, b }, false);
            Assert.AreEqual(4, parent.transform.childCount);

            Undo.PerformUndo();

            Assert.AreEqual(2, parent.transform.childCount);
            Assert.AreEqual("A", parent.transform.GetChild(0).name);
            Assert.AreEqual("B", parent.transform.GetChild(1).name);
        }

        [Test]
        public void Replace_RedoAfterUndo_KeepsSiblingOrder()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);
            Make("C", parent.transform);
            SetLocal(a, new Vector3(1, 1, 1), Vector3.zero, Vector3.one);

            PrefabInstanceReplacer.Replace(_prefab, new[] { a, b }, true);
            Undo.PerformUndo();
            Undo.PerformRedo();

            Assert.AreEqual(3, parent.transform.childCount);
            Assert.AreEqual("TmpReplacement", parent.transform.GetChild(0).name);
            Assert.AreEqual("TmpReplacement", parent.transform.GetChild(1).name);
            Assert.AreEqual("C", parent.transform.GetChild(2).name);
            Assert.AreEqual(new Vector3(1, 1, 1), parent.transform.GetChild(0).localPosition);
        }

        [Test]
        public void Append_RedoAfterUndo_KeepsEachInstanceJustAfterItsOriginal()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);
            Make("C", parent.transform);

            PrefabInstanceReplacer.Replace(_prefab, new[] { a, b }, false);
            Undo.PerformUndo();
            Undo.PerformRedo();

            Assert.AreEqual(5, parent.transform.childCount);
            Assert.AreEqual("A", parent.transform.GetChild(0).name);
            Assert.AreEqual("TmpReplacement", parent.transform.GetChild(1).name);
            Assert.AreEqual("B", parent.transform.GetChild(2).name);
            Assert.AreEqual("TmpReplacement", parent.transform.GetChild(3).name);
            Assert.AreEqual("C", parent.transform.GetChild(4).name);
        }

        private static Texture2D GetTestIcon()
        {
            Texture2D? icon = EditorGUIUtility.IconContent("sv_icon_dot3_pix16_gizmo").image as Texture2D;
            Assert.IsNotNull(icon, "built-in test icon not found");
            return icon!;
        }

        [Test]
        public void Replace_CopiesTheTargetsIconToTheInstance()
        {
            GameObject parent = Make("Parent");
            GameObject target = Make("Target", parent.transform);
            GameObject child = Make("TargetChild", target.transform);
            Texture2D icon = GetTestIcon();
            EditorGUIUtility.SetIconForObject(target, icon);

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(icon, EditorGUIUtility.GetIconForObject(result[0]));
        }

        [Test]
        public void Replace_WithoutAnIcon_LeavesTheInstanceWithThePrefabsIcon()
        {
            GameObject target = Make("Target");
            GameObject baseline = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
            _made.Add(baseline);
            Texture2D? expected = EditorGUIUtility.GetIconForObject(baseline);

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(expected, EditorGUIUtility.GetIconForObject(result[0]));
        }

        [Test]
        public void Replace_UndoBringsBackTheOriginalWithItsIcon_RedoGivesTheInstanceTheIcon()
        {
            GameObject parent = Make("Parent");
            GameObject target = Make("Target", parent.transform);
            Texture2D icon = GetTestIcon();
            EditorGUIUtility.SetIconForObject(target, icon);

            PrefabInstanceReplacer.Replace(_prefab, new[] { target }, true);
            Undo.PerformUndo();

            Assert.AreEqual(1, parent.transform.childCount);
            Transform restored = parent.transform.GetChild(0);
            Assert.AreEqual("Target", restored.name);
            Assert.AreEqual(icon, EditorGUIUtility.GetIconForObject(restored.gameObject));

            Undo.PerformRedo();

            Assert.AreEqual(1, parent.transform.childCount);
            Transform again = parent.transform.GetChild(0);
            Assert.AreEqual("TmpReplacement", again.name);
            Assert.AreEqual(icon, EditorGUIUtility.GetIconForObject(again.gameObject));
        }

        [Test]
        public void Replace_WithNoPrefab_ChangesNothing()
        {
            GameObject target = Make("Target");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no prefab asset"));

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(null, new[] { target }, true);

            Assert.AreEqual(0, result.Count);
            Assert.IsTrue(target != null);
        }

        [Test]
        public void Replace_WithSceneObjectAsPrefab_ChangesNothing()
        {
            GameObject notPrefab = Make("NotAPrefab");
            GameObject target = Make("Target");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no prefab asset"));

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(notPrefab, new[] { target }, true);

            Assert.AreEqual(0, result.Count);
            Assert.IsTrue(target != null);
            Assert.IsTrue(notPrefab != null);
        }

        [Test]
        public void Replace_WithPrefabInstanceAsPrefab_ChangesNothing()
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
            _made.Add(instance);
            GameObject target = Make("Target");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no prefab asset"));

            Assert.AreEqual(0, PrefabInstanceReplacer.Replace(instance, new[] { target }, true).Count);
            Assert.IsTrue(target != null);
        }

        [Test]
        public void Replace_WithNoTargets_ChangesNothing()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no usable scene objects"));

            Assert.AreEqual(0, PrefabInstanceReplacer.Replace(_prefab, new GameObject?[] { null, _prefab }, true).Count);
        }

        [Test]
        public void Replace_IgnoresChildOfAnotherTarget_InsteadOfThrowing()
        {
            GameObject parent = Make("Parent");
            GameObject child = Make("Child", parent.transform);

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { parent, child }, true);

            Assert.AreEqual(1, result.Count);
            Assert.IsTrue(parent == null);
            _made.Add(result[0]);
        }

        [Test]
        public void Replace_IgnoresDuplicateTargets()
        {
            GameObject target = Make("Target");

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { target, target }, true);

            Assert.AreEqual(1, result.Count);
            _made.Add(result[0]);
        }

        [Test]
        public void Replace_SkipsPartOfPrefabInstance_AndKeepsIt()
        {
            GameObject withChild = new GameObject("TmpReplacement");
            new GameObject("Kid").transform.SetParent(withChild.transform, false);
            GameObject nestedPrefab = PrefabUtility.SaveAsPrefabAsset(withChild, Folder + "/Nested.prefab");
            Object.DestroyImmediate(withChild);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(nestedPrefab);
            _made.Add(instance);
            GameObject kid = instance.transform.GetChild(0).gameObject;
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("part of a prefab instance"));
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no usable scene objects"));

            IReadOnlyList<GameObject> result = PrefabInstanceReplacer.Replace(_prefab, new[] { kid }, true);

            Assert.AreEqual(0, result.Count);
            Assert.IsTrue(kid != null);
        }

        [Test]
        public void Replace_ReplacesPrefabInstanceRoot()
        {
            GameObject existing = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
            _made.Add(existing);
            existing.transform.localPosition = new Vector3(7, 8, 9);

            GameObject instance = PrefabInstanceReplacer.Replace(_prefab, new[] { existing }, true)[0];

            Assert.IsTrue(existing == null);
            Assert.AreEqual(new Vector3(7, 8, 9), instance.transform.localPosition);
            _made.Add(instance);
        }

        [Test]
        public void TrySplitSelection_AcceptsOnePrefabAndSceneObjects()
        {
            GameObject a = Make("A");
            GameObject b = Make("B");

            bool ok = PrefabInstanceReplacer.TrySplitSelection(new GameObject?[] { a, _prefab, b }, out GameObject? prefab, out List<GameObject> scene);

            Assert.IsTrue(ok);
            Assert.AreSame(_prefab, prefab);
            CollectionAssert.AreEqual(new[] { a, b }, scene);
        }

        [Test]
        public void TrySplitSelection_RejectsNoPrefab_NoSceneObject_TwoPrefabs()
        {
            GameObject a = Make("A");
            GameObject b = Make("B");
            Assert.IsFalse(PrefabInstanceReplacer.TrySplitSelection(new GameObject?[] { a, b }, out _, out _));
            Assert.IsFalse(PrefabInstanceReplacer.TrySplitSelection(new GameObject?[] { _prefab }, out _, out _));
            Assert.IsFalse(PrefabInstanceReplacer.TrySplitSelection(new GameObject?[] { _prefab, _prefab, a }, out _, out _));
        }

        [Test]
        public void TrySplitSelection_RejectsPrefabInstanceInPlaceOfPrefab()
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
            _made.Add(instance);
            GameObject a = Make("A");

            Assert.IsFalse(PrefabInstanceReplacer.TrySplitSelection(new GameObject?[] { instance, a }, out _, out _));
        }

        [TestCase("Tools/Toolbox/Replace Prefab Instance")]
        [TestCase("Tools/Toolbox/Append Prefab Instance")]
        public void MenuItem_WithoutPrefabSelected_IsRefusedByItsValidateFunction(string menuPath)
        {
            // Unity 6 ignored the validate function while its path lacked the item's shortcut, so the menu stayed enabled.
            Object[] previous = Selection.objects;
            try
            {
                GameObject a = Make("A");
                Selection.objects = new Object[] { a };

                Assert.IsFalse(EditorApplication.ExecuteMenuItem(menuPath), "The menu item ran although no prefab was selected.");
            }
            finally
            {
                Selection.objects = previous;
            }
        }
    }
}
