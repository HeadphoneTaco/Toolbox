#nullable enable
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class ToggleBindingEditorTests
    {
        [Test]
        public void Inspector_HidesVariableFoldoutUntilAVariableIsAssigned_ThenShowsIt()
        {
            GameObject go = new GameObject("toggleBinding");
            GameVariableBool variable = ScriptableObject.CreateInstance<GameVariableBool>();
            UnityEditor.Editor? editor = null;
            try
            {
                ToggleBinding binding = go.AddComponent<ToggleBinding>();
                editor = UnityEditor.Editor.CreateEditor(binding);
                Assert.IsInstanceOf<ToggleBindingEditor>(editor);

                VisualElement root = editor.CreateInspectorGUI();
                Foldout foldout = root.Q<Foldout>();
                Assert.NotNull(foldout);
                Assert.AreEqual(DisplayStyle.None, foldout.style.display.value);
                Assert.AreEqual(0, foldout.Query<InspectorElement>().ToList().Count);

                SerializedObject so = editor.serializedObject;
                so.FindProperty(ToggleBindingEditor.VariableProperty).objectReferenceValue = variable;
                so.ApplyModifiedPropertiesWithoutUndo();

                VisualElement second = editor.CreateInspectorGUI();
                Foldout shown = second.Q<Foldout>();
                Assert.AreEqual(DisplayStyle.Flex, shown.style.display.value);
                Assert.AreEqual(1, shown.Query<InspectorElement>().ToList().Count, "the variable's own inspector is inside the foldout");
            }
            finally
            {
                if (editor != null)
                {
                    Object.DestroyImmediate(editor);
                }

                Object.DestroyImmediate(go);
                Object.DestroyImmediate(variable);
            }
        }
    }
}
