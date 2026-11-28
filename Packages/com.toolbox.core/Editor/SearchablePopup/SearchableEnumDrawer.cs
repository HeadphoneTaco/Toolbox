#nullable enable
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Draws a [SearchableEnum] field as a button opening the searchable pop-up. Works as a UI Toolkit
    /// drawer (the Inspector) and, for IMGUI-drawn places, through OnGUI.
    /// </summary>
    [CustomPropertyDrawer(typeof(SearchableEnumAttribute))]
    public class SearchableEnumDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.Enum)
            {
                return new HelpBox(property.propertyPath + " is not an enum field", HelpBoxMessageType.Error);
            }

            if (EnumFlagsDetector.IsFlags(property) && fieldInfo != null)
            {
                EnumFlagsField flags = new EnumFlagsField(property.displayName, (Enum)Activator.CreateInstance(fieldInfo.FieldType));
                flags.AddToClassList(BaseField<Enum>.alignedFieldUssClassName);
                flags.BindProperty(property);
                return flags;
            }

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.AddToClassList(BaseField<string>.ussClassName);
            row.AddToClassList(BaseField<string>.alignedFieldUssClassName);

            Label label = new Label(property.displayName) { tooltip = property.tooltip };
            label.AddToClassList(BaseField<string>.labelUssClassName);
            row.Add(label);

            Button button = new Button { text = EnumPopupModel.ButtonText(property.enumDisplayNames, property.enumValueIndex) };
            button.style.flexGrow = 1;
            button.style.unityTextAlign = TextAnchor.MiddleLeft;
            button.clicked += () => SearchablePopup.ShowEnumPopup(button.worldBound, property, property.enumDisplayNames);
            row.Add(button);

            row.TrackPropertyValue(property, changed => button.text = EnumPopupModel.ButtonText(changed.enumDisplayNames, changed.enumValueIndex));
            return row;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SearchablePopup.EnumPropertyField(position, property, label);
        }
    }
}
