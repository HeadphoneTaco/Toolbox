#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// Gives Auto Fill (in the Core package) a fast way to find the prefabs that hold a component: it asks the reference
    /// database which assets use the component's script, instead of loading every prefab. Answers null (search normally)
    /// whenever it cannot be sure.
    /// </summary>
    internal static class AutoFillPrefabSearch
    {
        [InitializeOnLoadMethod]
        private static void Register()
        {
            AutoFillAssetFinder.ComponentPrefabSearch = Find;
        }

        /// <summary>
        /// The GUIDs of the prefabs that may hold <paramref name="componentType"/> or a type derived from it, or null for "no answer".
        /// A prefab variant counts when its base prefab holds the component.
        /// </summary>
        internal static IReadOnlyList<string>? Find(Type componentType)
        {
            if (!GuidDataService.IsAvailable)
            {
                return null;
            }

            Guid? ownScript = FindScriptGuid(componentType);
            if (ownScript == null)
            {
                // Built-in components and types without a script file of their own have no script to look up.
                return null;
            }

            List<Guid> scripts = new List<Guid> { ownScript.Value };
            foreach (Type derived in TypeCache.GetTypesDerivedFrom(componentType))
            {
                Guid? derivedScript = FindScriptGuid(derived);
                if (derivedScript != null)
                {
                    scripts.Add(derivedScript.Value);
                }
            }

            Dictionary<Guid, FileEntry> found = new Dictionary<Guid, FileEntry>();
            List<Guid> next = scripts;
            while (next.Count > 0)
            {
                List<Guid> prefabs = new List<Guid>();
                foreach (FileEntry user in GuidDataService.LoadUsedBy(next.ToArray()))
                {
                    if (found.TryAdd(user.Guid, user) && user.Path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    {
                        prefabs.Add(user.Guid);
                    }
                }

                // Prefab variants only name their base prefab, so follow the prefabs one level further each round.
                next = prefabs;
            }

            return found.Values.Select(file => file.GuidString).ToList();
        }

        private static Guid? FindScriptGuid(Type type)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:MonoScript " + type.Name))
            {
                MonoScript? script = AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(guid));
                if (script != null && script.GetClass() == type && Guid.TryParse(guid, out Guid parsed))
                {
                    return parsed;
                }
            }

            return null;
        }
    }
}
