#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Draws a <see cref="ReadOnlyAttribute"/> property greyed out. UI Toolkit inspectors use
    /// <see cref="CreatePropertyGUI"/>; the IMGUI methods remain for IMGUI inspectors (custom editors and
    /// <see cref="ReorderableListGUI{T}"/> rows).
    /// </summary>
    [CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
    public class ReadOnlyDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            PropertyField field = new PropertyField(property);
            field.SetEnabled(false);
            return field;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            bool wasEnabled = GUI.enabled;
            GUI.enabled = false;
            try
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
            finally
            {
                GUI.enabled = wasEnabled;
            }
        }
    }
}
