#nullable enable
using System;
using System.Collections;
using System.Reflection;
using UnityEditor;

namespace Toolbox.Core.Editor
{
    /// <summary>Finds the enum type behind a serialized property so [Flags] enums can be told apart.</summary>
    internal static class EnumFlagsDetector
    {
        private const BindingFlags AnyField = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static bool IsFlags(SerializedProperty property)
        {
            Type? type = ResolveType(property);
            return type != null && type.IsEnum && type.IsDefined(typeof(FlagsAttribute), false);
        }

        /// <summary>Walks the property path from the target object's type; null when a part cannot be resolved.</summary>
        internal static Type? ResolveType(SerializedProperty property)
        {
            UnityEngine.Object? target = property.serializedObject.targetObject;
            if (target == null)
            {
                return null;
            }

            Type? type = target.GetType();
            string[] parts = property.propertyPath.Split('.');
            foreach (string part in parts)
            {
                if (type == null)
                {
                    return null;
                }

                if (part == "Array")
                {
                    continue;
                }

                if (part.StartsWith("data[", StringComparison.Ordinal))
                {
                    type = ElementType(type);
                    continue;
                }

                type = FindField(type, part)?.FieldType;
            }

            return type;
        }

        private static Type? ElementType(Type type)
        {
            if (type.IsArray)
            {
                return type.GetElementType();
            }

            if (type.IsGenericType && typeof(IList).IsAssignableFrom(type))
            {
                return type.GetGenericArguments()[0];
            }

            return null;
        }

        private static FieldInfo? FindField(Type type, string name)
        {
            for (Type? t = type; t != null; t = t.BaseType)
            {
                FieldInfo? field = t.GetField(name, AnyField | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field;
                }
            }

            return null;
        }
    }
}
