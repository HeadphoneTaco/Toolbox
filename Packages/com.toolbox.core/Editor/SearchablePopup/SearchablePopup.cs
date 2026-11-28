#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Searchable pop-up for choosing one entry from a list of labels. '/' in a label makes a sub-menu.
    /// Built on Unity's AdvancedDropdown, so it works from IMGUI and UI Toolkit alike.
    /// </summary>
    public static class SearchablePopup
    {
        public delegate void SelectedIndexEventHandler(int selectedIndex);

        public delegate void CreateItemEventHandler(string name);

        /// <summary>
        /// Opens the pop-up under <paramref name="buttonPosition"/>. Choosing a label calls
        /// <paramref name="onSelection"/> with its index in <paramref name="labels"/>. When
        /// <paramref name="onCreateItem"/> is given a "Create new..." entry asks for a name and calls it.
        /// </summary>
        public static void ShowAsPopup(Rect buttonPosition, GUIContent[] labels, int selectedIndex, SelectedIndexEventHandler onSelection, CreateItemEventHandler? onCreateItem = null)
        {
            SearchablePopupDropdown? dropdown = null;
            Action? onCreate = null;
            if (onCreateItem != null)
            {
                onCreate = () => CreateItemPrompt.Show(dropdown!.ExistingPaths, name => onCreateItem(name));
            }

            dropdown = new SearchablePopupDropdown(labels, index => onSelection?.Invoke(index), onCreate, buttonPosition.width);
            foreach (int duplicate in dropdown.Duplicates)
            {
                Debug.LogWarning("Searchable pop-up: duplicate entry \"" + labels[duplicate].text + "\" was left out.");
            }

            dropdown.Show(buttonPosition);
        }

        /// <summary>Draws a searchable enum field in the IMGUI layout system, labelled with the property's name.</summary>
        public static void EnumPropertyField(SerializedProperty property)
        {
            EnumPropertyField(property, new GUIContent(property.displayName, property.tooltip));
        }

        /// <summary>Draws a searchable enum field in the IMGUI layout system.</summary>
        public static void EnumPropertyField(SerializedProperty property, GUIContent label)
        {
            Rect position = EditorGUILayout.GetControlRect(true, EditorGUIUtility.singleLineHeight);
            EnumPropertyField(position, property, label);
        }

        /// <summary>
        /// Draws a searchable enum field in a given rect. [Flags] enums are drawn with Unity's mask
        /// field (their value is a set of bits, not one index) and non-enum properties show an error.
        /// </summary>
        public static void EnumPropertyField(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Enum)
            {
                EditorGUI.HelpBox(position, property.propertyPath + " is not an enum field", MessageType.Error);
                return;
            }

            string[] names = property.enumDisplayNames;
            if (EnumFlagsDetector.IsFlags(property))
            {
                EditorGUI.BeginChangeCheck();
                int mask = EditorGUI.MaskField(position, label, property.enumValueFlag, names);
                if (EditorGUI.EndChangeCheck())
                {
                    property.enumValueFlag = mask;
                    property.serializedObject.ApplyModifiedProperties();
                }

                return;
            }

            Rect buttonRect = EditorGUI.PrefixLabel(position, label);
            GUIContent valueContent = new GUIContent(EnumPopupModel.ButtonText(names, property.enumValueIndex));
            if (GUI.Button(buttonRect, valueContent, EditorStyles.popup))
            {
                ShowEnumPopup(buttonRect, property, names);
            }
        }

        internal static void ShowEnumPopup(Rect buttonRect, SerializedProperty property, string[] names)
        {
            SerializedObject serializedObject = property.serializedObject;
            string path = property.propertyPath;
            ShowAsPopup(buttonRect, EnumPopupModel.Labels(names), property.enumValueIndex, index => SelectEnumPropertyValue(serializedObject, path, index));
        }

        private static void SelectEnumPropertyValue(SerializedObject serializedObject, string path, int selectedIndex)
        {
            // Looked up again by path: the property passed to the draw call is not safe to keep after OnGUI returns.
            SerializedProperty? property = serializedObject.FindProperty(path);
            if (property == null || selectedIndex < 0 || selectedIndex >= property.enumDisplayNames.Length)
            {
                return;
            }

            serializedObject.Update();
            property.enumValueIndex = selectedIndex;
            serializedObject.ApplyModifiedProperties();
        }
    }
}
