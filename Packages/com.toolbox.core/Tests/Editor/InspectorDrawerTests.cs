#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Tests.Editor
{
    public class InspectorDrawerTests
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
        public void ReadOnlyDrawer_BuildsADisabledPropertyField()
        {
            VisualElement element = new ReadOnlyDrawer().CreatePropertyGUI(_so.FindProperty("ReadOnlyValue"));
            Assert.IsInstanceOf<PropertyField>(element);
            Assert.IsFalse(element.enabledSelf);
        }

        [Test]
        public void ToggleButton_Flip_WritesTheBoolBack()
        {
            SerializedProperty property = _so.FindProperty("Toggled");
            ToggleButtonAttributeEditor.Flip(property);
            Assert.IsTrue(_data.Toggled);
            ToggleButtonAttributeEditor.Flip(property);
            Assert.IsFalse(_data.Toggled);
        }

        [Test]
        public void ToggleButton_BuildsAButtonThatShowsTheState()
        {
            SerializedProperty property = _so.FindProperty("Toggled");
            Button button = (Button)new ToggleButtonAttributeEditor().CreatePropertyGUI(property);
            Assert.AreEqual(property.displayName, button.text);
            Assert.IsFalse(button.ClassListContains("toolbox-toggle-button--on"));

            _data.Toggled = true;
            _so.Update();
            ToggleButtonAttributeEditor.Refresh(button, _so.FindProperty("Toggled"));
            Assert.IsTrue(button.ClassListContains("toolbox-toggle-button--on"));
            Assert.AreEqual(ToggleButtonAttributeEditor.OnColor, button.style.backgroundColor.value);
        }

        [Test]
        public void ToggleButton_OnANonBool_ShowsAnErrorInsteadOfThrowing()
        {
            // The original called boolValue on any field type, which throws for an int.
            VisualElement element = new ToggleButtonAttributeEditor().CreatePropertyGUI(_so.FindProperty("NotABool"));
            Label label = (Label)element;
            StringAssert.Contains("needs a bool", label.text);
        }
    }
}
