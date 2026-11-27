#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class UnityExtensionsTests
    {
        private GameObject _root = null!;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        private Transform AddChild(string name, Transform? parent = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent != null ? parent : _root.transform, false);
            return go.transform;
        }

        [Test]
        public void GetChildren_ListsDirectChildrenInOrder()
        {
            Transform a = AddChild("A");
            Transform b = AddChild("B");
            AddChild("Grandchild", a);

            List<Transform> children = _root.transform.GetChildren();

            Assert.AreEqual(2, children.Count);
            Assert.AreSame(a, children[0]);
            Assert.AreSame(b, children[1]);
        }

        [Test]
        public void DestroyAllChildren_RemovesEveryChild()
        {
            AddChild("A");
            AddChild("B");
            _root.transform.DestroyAllChildren();
            Assert.AreEqual(0, _root.transform.childCount);

            ((Transform?)null).DestroyAllChildren();
            ((MonoBehaviour?)null).DestroyAllChildren();
        }

        [Test]
        public void GetOrAddComponent_AddsOnceThenReuses()
        {
            BoxCollider first = _root.GetOrAddComponent<BoxCollider>();
            BoxCollider second = _root.transform.GetOrAddComponent<BoxCollider>();
            Assert.AreSame(first, second);
            Assert.AreEqual(1, _root.GetComponents<BoxCollider>().Length);
        }

        [Test]
        public void GetOrAddChildGameObject_FindsOrCreatesAnIdentityChild()
        {
            GameObject created = _root.GetOrAddChildGameObject("Kid");
            Assert.AreSame(_root.transform, created.transform.parent);
            Assert.AreEqual(Vector3.zero, created.transform.localPosition);
            Assert.AreSame(created, _root.GetOrAddChildGameObject("Kid"));
            Assert.AreEqual(1, _root.transform.childCount);
        }

        [Test]
        public void ResetTransformAndIsReset()
        {
            Transform t = AddChild("T");
            Assert.IsTrue(t.IsReset());

            t.localPosition = Vector3.one;
            t.localScale = Vector3.one * 3;
            t.localRotation = Quaternion.Euler(10, 20, 30);
            Assert.IsFalse(t.IsReset());

            t.ResetTransform();
            Assert.IsTrue(t.IsReset());
            Assert.IsFalse(((Transform?)null).IsReset());
            ((Transform?)null).ResetTransform();
        }

        [Test]
        public void SetParentRoot_ParentsWithIdentityLocalPose()
        {
            Transform parent = AddChild("Parent");
            Transform child = AddChild("Child");
            child.localPosition = new Vector3(5, 5, 5);

            child.SetParentRoot(parent);

            Assert.AreSame(parent, child.parent);
            Assert.AreEqual(Vector3.zero, child.localPosition);
            Assert.AreEqual(Quaternion.identity, child.localRotation);
        }

        [Test]
        public void PauseAndResume_SetAnimatorSpeed()
        {
            Animator animator = _root.AddComponent<Animator>();
            animator.Pause();
            Assert.Less(animator.speed, 0.001f);
            animator.Resume();
            Assert.AreEqual(1f, animator.speed);
            animator.Resume(2f);
            Assert.AreEqual(2f, animator.speed);
        }

        [Test]
        public void TransformRotation_AndInverse_RoundTrip()
        {
            _root.transform.rotation = Quaternion.Euler(0, 90, 0);
            Quaternion local = Quaternion.Euler(30, 0, 0);

            Quaternion world = _root.transform.TransformRotation(local);
            Quaternion back = _root.transform.InverseTransformRotation(world);

            Assert.IsTrue(back.Approximately(local, 1e-4f) || back.Approximately(new Quaternion(-local.x, -local.y, -local.z, -local.w), 1e-4f));
            Assert.AreEqual(1f, world.x * world.x + world.y * world.y + world.z * world.z + world.w * world.w, 1e-4f);
        }

        [Test]
        public void SetGlobalScale_SetsTheLossyScale()
        {
            _root.transform.localScale = new Vector3(2, 2, 2);
            Transform child = AddChild("Child");

            child.SetGlobalScale(new Vector3(4, 6, 8));

            Assert.IsTrue(child.lossyScale.Approximately(new Vector3(4, 6, 8), 1e-4f));
        }

        [Test]
        public void Pose_RoundTripsThroughTransform()
        {
            Transform t = AddChild("Posed");
            Pose pose = new Pose(new Vector3(1, 2, 3), Quaternion.Euler(0, 45, 0));
            t.SetPose(pose);

            Pose read = t.ToPose();
            Assert.IsTrue(read.position.Approximately(pose.position, 1e-4f));
            Assert.IsTrue(read.rotation.Approximately(pose.rotation, 1e-4f));
            Assert.IsTrue(t.gameObject.ToPose().position.Approximately(pose.position, 1e-4f));
        }

        [Test]
        public void Pose_NullOrDestroyed_IsIdentity()
        {
            Assert.AreEqual(Vector3.zero, ((Transform?)null).ToPose().position);
            Assert.AreEqual(Quaternion.identity, ((GameObject?)null).ToPose().rotation);
        }
    }
}
