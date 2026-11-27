#nullable enable
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Fills empty object-reference fields marked with [AutoFill] and its variants. Not in play mode,
    /// never on array elements, never re-assigns an equal value.
    /// </summary>
    [CustomPropertyDrawer(typeof(AutoFillAttribute), true)]
    public class AutoFillDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            Type fieldType = fieldInfo != null ? fieldInfo.FieldType : typeof(Object);
            if (CanAutoFill(property) && NeedsFilling(property))
            {
                FillValue(property, (AutoFillAttribute)attribute, fieldType);
            }

            ObjectField field = new ObjectField(property.displayName)
            {
                objectType = fieldType,
                allowSceneObjects = true
            };
            field.AddToClassList(ObjectField.alignedFieldUssClassName);
            field.BindProperty(property);
            return field;
        }

        private static bool CanAutoFill(SerializedProperty property)
        {
            if (property.isArray || property.propertyPath.EndsWith("]", StringComparison.Ordinal))
            {
                return false;
            }

            return property.propertyType == SerializedPropertyType.ObjectReference;
        }

        private static bool NeedsFilling(SerializedProperty property)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return false;
            }

            return !property.hasMultipleDifferentValues && property.objectReferenceValue == null;
        }

        private static void FillValue(SerializedProperty property, AutoFillAttribute autoFill, Type searchType)
        {
            bool anyFilled = false;
            foreach (Object targetObject in property.serializedObject.targetObjects)
            {
                Transform? root = GetTransform(targetObject);
                if (root == null)
                {
                    Debug.LogWarning($"Couldn't find a Transform for {targetObject}.", targetObject);
                    continue;
                }

                SerializedObject single = new SerializedObject(targetObject);
                SerializedProperty singleProperty = single.FindProperty(property.propertyPath);
                if (singleProperty == null)
                {
                    Debug.LogWarning($"Couldn't find {property.propertyPath} property for {targetObject}.", targetObject);
                    continue;
                }

                Object? value = Search(autoFill, root, searchType);
                if (value == null)
                {
                    continue;
                }

                // Don't overwrite an equal value: that would make Prefab variants look modified.
                if (singleProperty.objectReferenceValue != value)
                {
                    singleProperty.objectReferenceValue = value;
                    single.ApplyModifiedProperties();
                    anyFilled = true;
                }
            }

            if (anyFilled)
            {
                property.serializedObject.Update();
                property.serializedObject.SetIsDifferentCacheDirty();
            }
        }

        internal static Object? Search(AutoFillAttribute autoFill, Transform root, Type searchType)
        {
            switch (autoFill)
            {
                case AutoFillFromChildrenAttribute _:
                    return AutoFillSearch.FindInChildren(root, searchType);
                case AutoFillFromParentAttribute _:
                    return AutoFillSearch.FindInParent(root, searchType);
                case AutoFillFromSceneAttribute _:
                    return AutoFillSearch.FindInScene(searchType);
                default:
                    return AutoFillSearch.FindInSelf(root, searchType);
            }
        }

        private static Transform? GetTransform(Object target)
        {
            switch (target)
            {
                case Component component:
                    return component.transform;
                case GameObject gameObject:
                    return gameObject.transform;
                default:
                    return null;
            }
        }
    }
}
