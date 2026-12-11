#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class EnumPopupTests
    {
        private SearchableEnumHolder _holder = null!;
        private SerializedObject _serialized = null!;

        [SetUp]
        public void SetUp()
        {
            _holder = ScriptableObject.CreateInstance<SearchableEnumHolder>();
            _serialized = new SerializedObject(_holder);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_holder);
        }

        [Test]
        public void ButtonText_IsTheChosenNameOrEmptyWhenOutOfRange()
        {
            string[] names = { "A", "B" };

            Assert.That(EnumPopupModel.ButtonText(names, 1), Is.EqualTo("B"));
            Assert.That(EnumPopupModel.ButtonText(names, -1), Is.Empty);
            Assert.That(EnumPopupModel.ButtonText(names, 2), Is.Empty);
        }

        [Test]
        public void Labels_KeepOneLabelPerNameInOrder()
        {
            GUIContent[] labels = EnumPopupModel.Labels(new[] { "Group/A", "B" });

            Assert.That(labels.Length, Is.EqualTo(2));
            Assert.That(labels[0].text, Is.EqualTo("Group/A"));
        }

        [Test]
        public void PlainEnum_IsNotFlags()
        {
            Assert.That(EnumFlagsDetector.IsFlags(_serialized.FindProperty("Plain")), Is.False);
        }

        [Test]
        public void FlagsEnum_IsFlags()
        {
            Assert.That(EnumFlagsDetector.IsFlags(_serialized.FindProperty("Flags")), Is.True);
        }

        [Test]
        public void FlagsEnum_InsideNestedClass_IsFound()
        {
            Assert.That(EnumFlagsDetector.IsFlags(_serialized.FindProperty("Nested.Flags")), Is.True);
        }

        [Test]
        public void FlagsEnum_InsideList_IsFound()
        {
            Assert.That(EnumFlagsDetector.IsFlags(_serialized.FindProperty("FlagsList.Array.data[0]")), Is.True);
        }

        [Test]
        public void PlainEnum_InsideArray_IsNotFlags()
        {
            Assert.That(EnumFlagsDetector.IsFlags(_serialized.FindProperty("PlainArray.Array.data[0]")), Is.False);
        }

        [Test]
        public void EnumLabels_BuildADropdownWithOneRowPerValue()
        {
            SerializedProperty property = _serialized.FindProperty("Plain");
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(EnumPopupModel.Labels(property.enumDisplayNames), _ => { }, null, 0f);

            Assert.That(dropdown.ExistingPaths, Is.EqualTo(property.enumDisplayNames));
            Assert.That(dropdown.Duplicates, Is.Empty);
        }
    }
}
