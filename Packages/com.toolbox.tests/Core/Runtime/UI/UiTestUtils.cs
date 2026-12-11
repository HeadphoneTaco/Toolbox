#nullable enable
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.PlayMode
{
    internal static class UiTestUtils
    {
        /// <summary>Sets a private serialized field, as the Inspector would.</summary>
        public static void Set(object target, string field, object? value)
        {
            FieldInfo? info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.NotNull(info, $"{target.GetType().Name} has no field {field}");
            info!.SetValue(target, value);
        }

        public static T Get<T>(object target, string field)
        {
            FieldInfo? info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.NotNull(info, $"{target.GetType().Name} has no field {field}");
            return (T)info!.GetValue(target)!;
        }

        /// <summary>A scratch object that is inactive, so fields can be set before OnEnable runs.</summary>
        public static GameObject Inactive(string name)
        {
            GameObject go = new GameObject(name);
            go.SetActive(false);
            return go;
        }
    }
}
