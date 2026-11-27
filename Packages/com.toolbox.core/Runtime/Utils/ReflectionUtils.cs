#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Reflection helpers for reading and writing properties by name, with a lookup cache.</summary>
    public static class ReflectionUtils
    {
        private const BindingFlags AllBindings = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly Dictionary<string, PropertyInfo?> _propertyCache = new Dictionary<string, PropertyInfo?>();

        /// <summary>The type of the named property on the target, or null when it has no such property.</summary>
        public static Type? GetPropertyType(object target, string propertyName)
        {
            PropertyInfo? info = target.GetType().FindProperty(propertyName);
            return info?.PropertyType;
        }

        public static bool HasProperty(object target, string propertyName)
        {
            return target.GetType().FindProperty(propertyName) != null;
        }

        private static PropertyInfo? FindProperty(this Type type, string propertyName)
        {
            string propertyPath = string.Format("{0}.{1}", type.FullName, propertyName);
            if (!_propertyCache.TryGetValue(propertyPath, out PropertyInfo? info))
            {
                info = type.GetProperty(propertyName, AllBindings);
                _propertyCache[propertyPath] = info;

                if (info == null)
                {
                    Debug.LogWarning("Property not found: " + propertyPath);
                }
            }

            return info;
        }

        /// <summary>Reads the named property. Throws when the property does not exist.</summary>
        public static T GetPropertyValue<T>(object obj, string propertyName)
        {
            return (T)obj.GetType().FindProperty(propertyName)!.GetValue(obj, null);
        }

        /// <summary>Writes the named property. Throws when the property does not exist.</summary>
        public static void SetPropertyValue(object obj, string propertyName, object value)
        {
            obj.GetType().FindProperty(propertyName)!.SetValue(obj, value, null);
        }
    }
}
