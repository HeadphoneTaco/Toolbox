#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// The prefab instance command that resets child transform overrides. It takes its targets as arguments, so it
    /// can be tested without a selection. Apply and revert were dropped: Unity's own Overrides dropdown applies or
    /// reverts several selected instances (owner's decision, pull request #96).
    /// </summary>
    public static class PrefabCommands
    {
        private const string ResetOverridesUndoName = "Reset Child Transform Overrides";

        /// <summary>True when the object is, or is inside, a prefab instance (not a prefab asset itself).</summary>
        public static bool IsInstance(GameObject? go)
        {
            return go != null && OutermostRoot(go) != null;
        }

        /// <summary>
        /// Reverts the transform overrides of each target and every transform below it, inactive ones included,
        /// leaving other overrides alone. Transforms that are not in a prefab instance are skipped.
        /// </summary>
        /// <returns>How many transforms were reverted.</returns>
        public static int ResetTransformOverrides(IEnumerable<Transform?> targets)
        {
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            List<Transform> seen = new List<Transform>();
            int count = 0;
            foreach (Transform? target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                foreach (Transform t in target.GetComponentsInChildren<Transform>(true))
                {
                    if (seen.Contains(t) || !PrefabUtility.IsPartOfPrefabInstance(t))
                    {
                        continue;
                    }

                    seen.Add(t);
                    try
                    {
                        if (RevertTransformOverrides(t))
                        {
                            count++;
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning($"Couldn't revert '{t.name}': {e.Message}", t);
                    }
                }
            }

            Undo.SetCurrentGroupName(ResetOverridesUndoName);
            Undo.CollapseUndoOperations(undoGroup);
            return count;
        }

        /// <summary>
        /// Reverts the overridden properties of the Transform component only. PrefabUtility.RevertObjectOverride was
        /// not used because it also reverted the other components' overrides of the same object.
        /// </summary>
        private static bool RevertTransformOverrides(Transform transform)
        {
            SerializedObject serialized = new SerializedObject(transform);
            List<string> paths = new List<string>();
            SerializedProperty property = serialized.GetIterator();
            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (property.prefabOverride)
                {
                    paths.Add(property.propertyPath);
                }
            }

            foreach (string path in paths)
            {
                PrefabUtility.RevertPropertyOverride(serialized.FindProperty(path), InteractionMode.UserAction);
            }

            return paths.Count > 0;
        }

        private static GameObject? OutermostRoot(GameObject go)
        {
            return PrefabUtility.GetOutermostPrefabInstanceRoot(go);
        }
    }
}
