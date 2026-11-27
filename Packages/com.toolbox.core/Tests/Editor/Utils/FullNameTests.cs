#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class FullNameTests
    {
        private GameObject _root = null!;
        private GameObject _child = null!;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root");
            _child = new GameObject("Child");
            _child.transform.SetParent(_root.transform, false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void NullObject_IsTheWordNull()
        {
            Assert.AreEqual("null", ((Object?)null).FullName());
        }

        [Test]
        public void DestroyedObject_IsTheWordNull()
        {
            GameObject temp = new GameObject("Temp");
            Object.DestroyImmediate(temp);
            Assert.AreEqual("null", temp.FullName());
        }

        [Test]
        public void Name_IsJustTheName()
        {
            Assert.AreEqual("Child", _child.FullName(FullName.Parts.Name));
        }

        [Test]
        public void FullScenePath_JoinsParentsWithSlashes()
        {
            Assert.AreEqual("Root/Child", _child.FullName(FullName.Parts.FullScenePath));
        }

        [Test]
        public void Default_AddsTheFullTypeName()
        {
            Assert.AreEqual("Root/Child:UnityEngine.GameObject", _child.FullName());
        }

        [Test]
        public void TypeName_UsesTheShortOrFullTypeName()
        {
            Assert.AreEqual("GameObject", _child.FullName(FullName.Parts.TypeName));
            Assert.AreEqual("UnityEngine.GameObject", _child.FullName(FullName.Parts.FullTypeName));
            Assert.AreEqual("Child:GameObject", _child.FullName(FullName.Parts.Name | FullName.Parts.TypeName));
        }

        [Test]
        public void ComponentName_UsesItsGameObjectPath()
        {
            Assert.AreEqual("Root/Child:UnityEngine.Transform", _child.transform.FullName());
        }

        [Test]
        public void UniqueName_AppendsTheSiblingIndex()
        {
            _child.transform.SetSiblingIndex(0);
            Assert.AreEqual("Child[0]", _child.FullName(FullName.Parts.UniqueName));
        }

        [Test]
        public void UniquePath_AddsAnIndexAfterEachLevel()
        {
            string expected = "Root[" + _root.transform.GetSiblingIndex() + "]/Child[" + _child.transform.GetSiblingIndex() + "]";
            Assert.AreEqual(expected, _child.FullName(FullName.Parts.UniquePath));
        }

        [Test]
        public void MaxLength_ElidesTheMiddle()
        {
            GameObject longName = new GameObject("abcdefghijklmnopqrstuvwxyz");
            try
            {
                Assert.AreEqual("ab...vwxyz", longName.FullName(FullName.Parts.Name, 10));
                Assert.AreEqual("abcdefghijklmnopqrstuvwxyz", longName.FullName(FullName.Parts.Name, 26));
                Assert.AreEqual("abcdefghijklmnopqrstuvwxyz", longName.FullName(FullName.Parts.Name, 0));
            }
            finally
            {
                Object.DestroyImmediate(longName);
            }
        }

        [Test]
        public void AssetPath_InEditor_UsesTheSceneNameForSceneObjects()
        {
            string result = _child.FullName(FullName.Parts.AssetPath | FullName.Parts.Name);
            Assert.IsTrue(result.EndsWith(" Child"), result);
        }
    }
}
