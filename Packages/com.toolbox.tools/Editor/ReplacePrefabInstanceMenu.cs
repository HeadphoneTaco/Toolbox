#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>Menu entries for <see cref="PrefabInstanceReplacer"/>. Items and shortcuts as in CoreUtils; menu moved from Tools/CoreUtils to Tools/Toolbox.</summary>
    public static class ReplacePrefabInstanceMenu
    {
        private const int GameObjectMenuOrder = 2000;

        [MenuItem("Tools/Toolbox/Replace Prefab Instance", true, GameObjectMenuOrder)]
        [MenuItem("Tools/Toolbox/Append Prefab Instance", true, GameObjectMenuOrder)]
        public static bool Validate()
        {
            return TryGetSelection(out _, out _);
        }

        [MenuItem("Tools/Toolbox/Replace Prefab Instance %&r", false, GameObjectMenuOrder)]
        public static void ReplaceMenuItem()
        {
            Run(true);
        }

        [MenuItem("Tools/Toolbox/Append Prefab Instance %&#r", false, GameObjectMenuOrder)]
        public static void AppendMenuItem()
        {
            Run(false);
        }

        private static void Run(bool deleteOriginals)
        {
            if (!TryGetSelection(out GameObject? prefab, out List<GameObject> sceneObjects))
            {
                return;
            }

            IReadOnlyList<GameObject> instances = PrefabInstanceReplacer.Replace(prefab, sceneObjects, deleteOriginals);
            if (instances.Count == 0)
            {
                return;
            }

            List<Object> newSelection = new List<Object> { prefab! };
            newSelection.AddRange(instances);
            Selection.objects = newSelection.ToArray();
        }

        private static bool TryGetSelection(out GameObject? prefab, out List<GameObject> sceneObjects)
        {
            prefab = null;
            sceneObjects = new List<GameObject>();
            if (Selection.objects.Length != Selection.gameObjects.Length)
            {
                return false;
            }

            return PrefabInstanceReplacer.TrySplitSelection(Selection.gameObjects, out prefab, out sceneObjects);
        }
    }
}
