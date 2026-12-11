#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class PropertyUtilsTests
    {
        private InspectorTestData _data = null!;
        private SerializedObject _so = null!;

        [SetUp]
        public void SetUp()
        {
            _data = ScriptableObject.CreateInstance<InspectorTestData>();
            _so = new SerializedObject(_data);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void GetTargetObject_NestedField_ReturnsTheField()
        {
            Assert.AreSame(_data.Single, _so.FindProperty("Single").GetTargetObject());
            Assert.AreEqual("single", ((InspectorTestData.Item)_so.FindProperty("Single").GetTargetObject()!).Label);
        }

        [Test]
        public void GetTargetObject_ListElement_ReturnsThatElement()
        {
            Assert.AreSame(_data.Items[1], _so.FindProperty("Items").GetArrayElementAtIndex(1).GetTargetObject());
        }

        [Test]
        public void GetTargetObject_MemberOfListElement_ReturnsTheMember()
        {
            Assert.AreEqual("a", _so.FindProperty("Items").GetArrayElementAtIndex(0).FindPropertyRelative("Label").GetTargetObject());
        }

        [Test]
        public void GetTargetObject_ArrayElement_ReturnsThatValue()
        {
            Assert.AreEqual(30, _so.FindProperty("Numbers").GetArrayElementAtIndex(2).GetTargetObject());
        }

        [Test]
        public void GetTargetObject_PrivateFieldOfBaseClass_IsFound()
        {
            Assert.AreEqual(7, PropertyUtils.GetTargetObject(_data, "_basePrivate"));
        }

        [Test]
        public void GetTargetObject_IndexPastTheEnd_ReturnsNull()
        {
            Assert.IsNull(PropertyUtils.GetTargetObject(_data, "Items.Array.data[9]"));
        }

        [Test]
        public void GetTargetObject_MissingMember_ReturnsNull()
        {
            Assert.IsNull(PropertyUtils.GetTargetObject(_data, "Nope.Deeper"));
        }

        [Test]
        public void GetTargetObject_IndexedMemberThatIsNotACollection_ReturnsNull()
        {
            Assert.IsNull(PropertyUtils.GetTargetObject(_data, "ReadOnlyValue.Array.data[0]"));
        }
    }
}
