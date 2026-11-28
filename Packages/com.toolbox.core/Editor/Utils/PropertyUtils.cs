#nullable enable
using System;
using System.Collections;
using System.Reflection;
using UnityEditor;

namespace Toolbox.Core.Editor
{
    public static class PropertyUtils
    {
        private const BindingFlags InstanceMembers = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

        /// <summary>
        /// Walks the property path with reflection and returns the object the property lives on, or null when
        /// any step is missing.
        /// </summary>
        public static object? GetTargetObject(this SerializedProperty prop)
        {
            return GetTargetObject(prop.serializedObject.targetObject, prop.propertyPath);
        }

        internal static object? GetTargetObject(object? root, string propertyPath)
        {
            string path = propertyPath.Replace(".Array.data[", "[");
            object? obj = root;
            foreach (string element in path.Split('.'))
            {
                int bracket = element.IndexOf('[');
                if (bracket >= 0)
                {
                    string elementName = element.Substring(0, bracket);
                    int index = Convert.ToInt32(element.Substring(bracket).Replace("[", "").Replace("]", ""));
                    obj = GetValue(obj, elementName, index);
                }
                else
                {
                    obj = GetValue(obj, element);
                }
            }

            return obj;
        }

        private static object? GetValue(object? source, string name)
        {
            if (source == null)
            {
                return null;
            }

            // Private fields of base classes are not returned by GetField on the derived type, so walk up.
            for (Type? type = source.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo? field = type.GetField(name, InstanceMembers | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(source);
                }
            }

            PropertyInfo? property = source.GetType().GetProperty(name, InstanceMembers | BindingFlags.IgnoreCase);
            return property?.GetValue(source, null);
        }

        private static object? GetValue(object? source, string name, int index)
        {
            if (GetValue(source, name) is not IEnumerable enumerable)
            {
                return null;
            }

            IEnumerator enumerator = enumerable.GetEnumerator();
            while (index-- >= 0)
            {
                if (!enumerator.MoveNext())
                {
                    return null;
                }
            }

            return enumerator.Current;
        }
    }
}
