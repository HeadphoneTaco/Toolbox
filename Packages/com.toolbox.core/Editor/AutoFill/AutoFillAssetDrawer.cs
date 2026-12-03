#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>Object field plus a button that opens a searchable drop-down of matching assets.</summary>
    [CustomPropertyDrawer(typeof(AutoFillAssetAttribute))]
    public class AutoFillAssetDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            AutoFillAssetAttribute attr = (AutoFillAssetAttribute)attribute;
            Type assetType = fieldInfo != null ? fieldInfo.FieldType : typeof(Object);
            bool isElement = property.propertyPath.EndsWith("]", StringComparison.Ordinal);

            List<AssetDropdownItem> items = new List<AssetDropdownItem>();
            if (property.propertyType == SerializedPropertyType.ObjectReference)
            {
                List<string> guids = AutoFillAssetFinder.FindGuids(assetType, attr.SearchFilter, attr.SearchFolder);
                List<AssetDropdownItem> found = new List<AssetDropdownItem>(guids.Count);
                foreach (string guid in guids)
                {
                    found.Add(AutoFillAssetFinder.ItemFromGuid(guid));
                }

                items = AutoFillAssetFinder.BuildItems(found, attr.CanBeNull);

                if (!isElement && !EditorApplication.isPlayingOrWillChangePlaymode && property.objectReferenceValue == null)
                {
                    AssetDropdownItem? chosen = AutoFillAssetFinder.ChooseDefault(items, attr.CanBeNull, attr.DefaultName);
                    if (chosen != null)
                    {
                        Assign(property, chosen, assetType);
                    }
                }
            }

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;

            ObjectField field = new ObjectField(property.displayName)
            {
                objectType = assetType,
                allowSceneObjects = false
            };
            field.AddToClassList(ObjectField.alignedFieldUssClassName);
            // The field must be allowed to shrink below the width of its text, or a narrow Inspector pushes the
            // button out of the row, where it is clipped and cannot be clicked.
            field.style.flexGrow = 1;
            field.style.flexShrink = 1;
            field.style.minWidth = 0;
            field.BindProperty(property);
            row.Add(field);

            Button button = new Button { text = "v", tooltip = "Search matching assets" };
            button.style.flexShrink = 0;
            button.clicked += () =>
            {
                AssetDropdown dropdown = new AssetDropdown(items, item => Assign(property, item, assetType));
                dropdown.Show(button.worldBound);
            };
            row.Add(button);
            return row;
        }

        private static void Assign(SerializedProperty property, AssetDropdownItem item, Type assetType)
        {
            Object? asset = item.IsNone ? null : AutoFillAssetFinder.LoadAsset(item.Guid, assetType);
            if (property.objectReferenceValue != asset)
            {
                property.objectReferenceValue = asset;
                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}
