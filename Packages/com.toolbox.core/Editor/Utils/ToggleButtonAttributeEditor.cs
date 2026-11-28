#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Draws a <see cref="ToggleButtonAttribute"/> bool as a toggle button. UI Toolkit inspectors use
    /// <see cref="CreatePropertyGUI"/>; <see cref="OnGUI"/> remains for IMGUI inspectors.
    /// </summary>
    [CustomPropertyDrawer(typeof(ToggleButtonAttribute))]
    public class ToggleButtonAttributeEditor : PropertyDrawer
    {
        internal static readonly Color OnColor = new Color(0.24f, 0.49f, 0.9f, 1f);

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.Boolean)
            {
                return CustomEditorStyle.CreateErrorLabel(NotBoolMessage(property));
            }

            SerializedProperty tracked = property.Copy();
            Button button = new Button { text = property.displayName };
            button.clicked += () => Flip(tracked);
            button.TrackPropertyValue(tracked, p => Refresh(button, p));
            Refresh(button, tracked);
            return button;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Boolean)
            {
                EditorGUI.LabelField(position, label.text, NotBoolMessage(property), CustomEditorStyle.ErrorLabel);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            bool value = GUI.Toggle(position, property.boolValue, label, GUI.skin.button);
            if (EditorGUI.EndChangeCheck())
            {
                property.boolValue = value;
            }

            EditorGUI.EndProperty();
        }

        internal static string NotBoolMessage(SerializedProperty property)
        {
            return $"[ToggleButton] needs a bool field, but '{property.displayName}' is {property.propertyType}.";
        }

        /// <summary>Flips the bool and writes it back.</summary>
        internal static void Flip(SerializedProperty property)
        {
            property.boolValue = !property.boolValue;
            property.serializedObject.ApplyModifiedProperties();
        }

        internal static void Refresh(Button button, SerializedProperty property)
        {
            bool on = !property.hasMultipleDifferentValues && property.boolValue;
            button.style.backgroundColor = on ? new StyleColor(OnColor) : new StyleColor(StyleKeyword.Null);
            button.EnableInClassList("toolbox-toggle-button--on", on);
        }
    }
}
