using System;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// The only reflection in the lighting copy and paste tool. Unity 6 has public API for the
    /// settings values but none for the native settings objects themselves, and Undo needs those
    /// objects. A missing member throws with a clear message instead of failing quietly.
    /// </summary>
    public static class LightingInternals
    {
        public const string RenderSettingsMethod = "GetRenderSettings";
        public const string LightmapSettingsMethod = "GetLightmapSettings";

        /// <summary>The native object behind RenderSettings, for Undo.</summary>
        public static Object GetRenderSettingsObject()
        {
            return Invoke(typeof(RenderSettings), RenderSettingsMethod);
        }

        /// <summary>The native object behind the scene's lightmap settings, for Undo.</summary>
        public static Object GetLightmapSettingsObject()
        {
            return Invoke(typeof(LightmapEditorSettings), LightmapSettingsMethod);
        }

        /// <summary>True when the named static method exists on the type (public or not).</summary>
        public static bool HasMethod(Type type, string methodName)
        {
            return Find(type, methodName) != null;
        }

        private static MethodInfo Find(Type type, string methodName)
        {
            return type.GetMethod(
                methodName,
                BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        }

        public static Object Invoke(Type type, string methodName)
        {
            MethodInfo method = Find(type, methodName);
            if (method == null)
            {
                throw new InvalidOperationException(
                    "Lighting copy and paste: Unity no longer has " + type.Name + "." + methodName
                    + ". The tool needs updating for this Unity version.");
            }

            Object value = method.Invoke(null, null) as Object;
            if (value == null)
            {
                throw new InvalidOperationException(
                    "Lighting copy and paste: " + type.Name + "." + methodName
                    + " returned nothing for the active scene.");
            }

            return value;
        }
    }
}
