#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class UnityUtilsTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _created)
            {
                if (go)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
        }

        private GameObject Make(string name, Transform? parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            _created.Add(go);
            return go;
        }

        [Test]
        public void TryParse_ReadsARectString()
        {
            Assert.IsTrue(UnityUtils.TryParse("(x:50, y:60, width:1920, height:1080)", out Rect rect));
            Assert.AreEqual(new Rect(50, 60, 1920, 1080), rect);
        }

        [Test]
        public void TryParse_BadText_ReturnsFalseAndZeroRect()
        {
            Assert.IsFalse(UnityUtils.TryParse("not a rect", out Rect rect));
            Assert.AreEqual(Rect.zero, rect);
        }

        [Test]
        public void GetGameObjectAndGetTransform_AcceptAnyKind()
        {
            GameObject go = Make("A");
            Assert.AreSame(go, UnityUtils.GetGameObject(go));
            Assert.AreSame(go, UnityUtils.GetGameObject(go.transform));
            Assert.AreSame(go.transform, UnityUtils.GetTransform(go));
            Assert.AreSame(go.transform, UnityUtils.GetTransform(go.transform));
            Assert.IsNull(UnityUtils.GetGameObject(null));
            Assert.IsNull(UnityUtils.GetTransform(ScriptableObject.CreateInstance<ScriptableObject>()));
        }

        [Test]
        public void DestroyObject_InEditMode_DestroysImmediately()
        {
            GameObject go = Make("Doomed");
            UnityUtils.DestroyObject(go.transform);
            Assert.IsTrue(go == null);
        }

        [Test]
        public void DestroyComponent_RemovesOnlyTheComponent()
        {
            GameObject go = Make("Holder");
            BoxCollider box = go.AddComponent<BoxCollider>();
            UnityUtils.DestroyComponent(box);
            Assert.IsTrue(box == null);
            Assert.IsTrue(go != null);
        }

        [Test]
        public void FindRecursive_FindsDeepDescendants()
        {
            GameObject root = Make("Root");
            GameObject mid = Make("Mid", root.transform);
            GameObject leaf = Make("Leaf", mid.transform);
            Assert.AreSame(leaf.transform, UnityUtils.FindRecursive(root.transform, "Leaf"));
            Assert.IsNull(UnityUtils.FindRecursive(root.transform, "Nope"));
        }

        [Test]
        public void GetPath_BuildsUniqueNamePathFromRoot()
        {
            GameObject root = Make("Root");
            GameObject child = Make("Child", root.transform);
            Assert.AreEqual("Root[" + root.transform.GetSiblingIndex() + "]/Child[0]", UnityUtils.GetPath(root, child.transform));
            Assert.AreEqual("Root/Child", child.transform.GetPath());
        }

        [Test]
        public void OrphanAndReadopt_RestoreParents()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", parent.transform);
            GameObject b = Make("B", parent.transform);

            Dictionary<GameObject, Transform?> orphans = UnityUtils.Orphan(new[] { a, b });
            Assert.IsNull(a.transform.parent);
            Assert.IsNull(b.transform.parent);
            Assert.AreSame(parent.transform, orphans[a]);

            UnityUtils.Readopt(orphans);
            Assert.AreSame(parent.transform, a.transform.parent);
            Assert.AreSame(parent.transform, b.transform.parent);
        }

        [Test]
        public void GetOrSet_AssignsOnlyWhenNullOrDestroyed()
        {
            int calls = 0;
            GameObject? field = null;
            GameObject first = UnityUtils.GetOrSet(ref field, () =>
            {
                calls++;
                return Make("Made");
            })!;
            GameObject second = UnityUtils.GetOrSet(ref field, () =>
            {
                calls++;
                return Make("Again");
            })!;

            Assert.AreSame(first, second);
            Assert.AreEqual(1, calls);

            Object.DestroyImmediate(first);
            GameObject third = UnityUtils.GetOrSet(ref field, () =>
            {
                calls++;
                return Make("Replacement");
            })!;
            Assert.AreEqual(2, calls);
            Assert.AreEqual("Replacement", third.name);
        }

        [Test]
        public void GetBounds_NoRenderersOrColliders_IsAZeroSizeBoxAtThePosition()
        {
            GameObject go = Make("Empty");
            go.transform.position = new Vector3(1, 2, 3);
            Bounds bounds = UnityUtils.GetBounds(go.transform);
            Assert.AreEqual(new Vector3(1, 2, 3), bounds.center);
            Assert.AreEqual(Vector3.zero, bounds.size);
        }

        [Test]
        public void GetBounds_WithColliders_EncapsulatesThemAndHonoursExclusions()
        {
            GameObject root = Make("Root");
            GameObject a = Make("A", root.transform);
            GameObject b = Make("B", root.transform);
            a.transform.position = new Vector3(-5, 0, 0);
            b.transform.position = new Vector3(5, 0, 0);
            BoxCollider boxA = a.AddComponent<BoxCollider>();
            boxA.size = Vector3.one * 2;
            BoxCollider boxB = b.AddComponent<BoxCollider>();
            boxB.size = Vector3.one * 2;

            Physics.SyncTransforms();
            Bounds both = UnityUtils.GetBounds(root.transform, UnityUtils.BoundsType.Collider);
            Assert.AreEqual(12f, both.size.x, 1e-3f);

            Bounds withoutB = UnityUtils.GetBounds(root.transform, UnityUtils.BoundsType.Collider, boxB);
            Assert.AreEqual(2f, withoutB.size.x, 1e-3f);

            Bounds withoutChild = UnityUtils.GetBounds(root.transform, UnityUtils.BoundsType.Collider, null, a.transform);
            Assert.AreEqual(2f, withoutChild.size.x, 1e-3f);
        }

        [Test]
        public void GetCenter_UsesColliderBounds()
        {
            GameObject go = Make("C");
            go.transform.position = new Vector3(4, 0, 0);
            go.AddComponent<BoxCollider>();
            Physics.SyncTransforms();
            Assert.IsTrue(UnityUtils.GetCenter(go.transform).Approximately(new Vector3(4, 0, 0), 1e-3f));
        }

        [Test]
        public void GetChildTypes_FindsConcreteSubclasses()
        {
            List<System.Type> events = UnityUtils.GetChildTypes<UnityEngine.Events.UnityEvent<bool>>();
            Assert.Contains(typeof(UnityEventBool), events);
        }

        [Test]
        public void GetRootObjects_IncludesNewRoots()
        {
            GameObject go = Make("RootCheck");
            Assert.Contains(go, UnityUtils.GetRootObjects());
        }

        [Test]
        public void SetUtilCamera_MakesItTheUtilCamera()
        {
            GameObject go = Make("Cam");
            Camera camera = go.AddComponent<Camera>();
            Camera? previous = UnityUtils.Camera;
            try
            {
                UnityUtils.SetUtilCamera(camera);
                Assert.AreSame(camera, UnityUtils.Camera);
                Assert.AreSame(go.transform, UnityUtils.CameraTransform);
            }
            finally
            {
                if (previous != null)
                {
                    UnityUtils.Camera = previous;
                }
            }
        }
    }
}
