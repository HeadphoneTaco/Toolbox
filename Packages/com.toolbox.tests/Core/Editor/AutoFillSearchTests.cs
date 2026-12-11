using NUnit.Framework;
using UnityEngine;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class AutoFillSearchTests
    {
        private GameObject _root;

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

        private GameObject Child(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        [Test]
        public void FindsOnSelf()
        {
            TestMarkerBehaviour marker = _root.AddComponent<TestMarkerBehaviour>();
            Assert.AreSame(marker, AutoFillSearch.FindInSelf(_root.transform, typeof(TestMarkerBehaviour)));
        }

        [Test]
        public void FindsOnParent()
        {
            TestMarkerBehaviour marker = _root.AddComponent<TestMarkerBehaviour>();
            GameObject child = Child("Child", _root.transform);
            Assert.AreSame(marker, AutoFillSearch.FindInParent(child.transform, typeof(TestMarkerBehaviour)));
        }

        [Test]
        public void FindsOnInactiveChild()
        {
            GameObject child = Child("Child", _root.transform);
            TestMarkerBehaviour marker = child.AddComponent<TestMarkerBehaviour>();
            child.SetActive(false);
            Assert.AreSame(marker, AutoFillSearch.FindInChildren(_root.transform, typeof(TestMarkerBehaviour)));
        }

        [Test]
        public void PrefersNearestChild()
        {
            GameObject a = Child("A", _root.transform);
            GameObject deep = Child("Deep", a.transform);
            deep.AddComponent<TestMarkerBehaviour>();
            GameObject b = Child("B", _root.transform);
            TestMarkerBehaviour near = b.AddComponent<TestMarkerBehaviour>();
            Assert.AreSame(near, AutoFillSearch.FindInChildren(_root.transform, typeof(TestMarkerBehaviour)));
        }

        [Test]
        public void ReturnsNullWhenMissing()
        {
            Assert.IsNull(AutoFillSearch.FindInChildren(_root.transform, typeof(TestMarkerBehaviour)));
        }

        [Test]
        public void SceneSearchIncludesInactive()
        {
            TestMarkerBehaviour marker = _root.AddComponent<TestMarkerBehaviour>();
            _root.SetActive(false);
            Assert.AreSame(marker, AutoFillSearch.FindInScene(typeof(TestMarkerBehaviour)));
        }
    }
}
