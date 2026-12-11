#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Tests.Editor
{
    public class EditorBaseTests
    {
        [Test]
        public void TypedEditor_ExposesTargetAndTargetsAsT()
        {
            InspectorTestData a = ScriptableObject.CreateInstance<InspectorTestData>();
            InspectorTestData b = ScriptableObject.CreateInstance<InspectorTestData>();
            InspectorTestEditor? editor = null;
            try
            {
                editor = (InspectorTestEditor)UnityEditor.Editor.CreateEditor(new Object[] { a, b }, typeof(InspectorTestEditor));
                Assert.AreSame(a, editor.ExposedTarget);
                Assert.AreEqual(new[] { a, b }, editor.ExposedTargets);
                Assert.AreSame(editor.ExposedTarget, editor.ExposedTarget);
            }
            finally
            {
                if (editor != null)
                {
                    Object.DestroyImmediate(editor);
                }

                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }
        }

        [Test]
        public void AttributeDrawer_ReturnsItsAttributeTyped()
        {
            InspectorTestDrawer drawer = new InspectorTestDrawer();
            ReadOnlyAttribute attribute = new ReadOnlyAttribute();
            drawer.SetAttribute(attribute);
            Assert.AreSame(attribute, drawer.ExposedAttribute);
        }

        [Test]
        public void ErrorLabel_UsesTheErrorColourAndBold()
        {
            Label label = CustomEditorStyle.CreateErrorLabel("boom");
            Assert.AreEqual("boom", label.text);
            Assert.AreEqual(CustomEditorStyle.ErrorColor, label.style.color.value);
            Assert.AreEqual(FontStyle.Bold, label.style.unityFontStyleAndWeight.value);
        }
    }
}
