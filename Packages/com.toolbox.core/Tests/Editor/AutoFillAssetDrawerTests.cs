#nullable enable
using System.Reflection;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Tests.Editor
{
    public class AutoFillAssetDrawerTests
    {
        private AutoFillDrawerTestData _data = null!;
        private SerializedObject _so = null!;

        [SetUp]
        public void SetUp()
        {
            _data = ScriptableObject.CreateInstance<AutoFillDrawerTestData>();
            _so = new SerializedObject(_data);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_data);
        }

        // Regression: the object field kept the width of its text and pushed the "v" button out of a narrow
        // Inspector, where it was clipped (seen in the owner's check of pull request #87).
        [Test]
        public void TheFieldShrinksAndTheButtonDoesNot_SoTheButtonStaysInANarrowInspector()
        {
            VisualElement row = BuildDrawer().CreatePropertyGUI(_so.FindProperty(nameof(AutoFillDrawerTestData.Pick)));

            ObjectField field = row.Q<ObjectField>();
            Button button = row.Q<Button>();
            Assert.IsNotNull(field);
            Assert.IsNotNull(button);
            Assert.AreEqual("v", button.text);
            Assert.AreEqual(1f, field.style.flexShrink.value, "the field may shrink");
            Assert.AreEqual(0f, field.style.minWidth.value.value, "the field may shrink below the width of its text");
            Assert.AreEqual(0f, button.style.flexShrink.value, "the button keeps its width");
        }

        private static AutoFillAssetDrawer BuildDrawer()
        {
            FieldInfo pick = typeof(AutoFillDrawerTestData).GetField(nameof(AutoFillDrawerTestData.Pick))!;
            AutoFillAssetDrawer drawer = new AutoFillAssetDrawer();
            SetPrivate(drawer, "m_Attribute", pick.GetCustomAttribute<AutoFillAssetAttribute>());
            SetPrivate(drawer, "m_FieldInfo", pick);
            return drawer;
        }

        // PropertyDrawer keeps its attribute and field in private fields that Unity fills; a test has to set them.
        private static void SetPrivate(PropertyDrawer drawer, string name, object? value)
        {
            FieldInfo? field = typeof(PropertyDrawer).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"PropertyDrawer.{name} no longer exists in this Unity version");
            field!.SetValue(drawer, value);
        }
    }
}
