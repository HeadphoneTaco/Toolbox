#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// The prefab instance commands (apply, revert, break, find source, reset transform overrides). Each takes its
    /// targets as arguments, so it can be tested without a selection.
    /// </summary>
    public static class PrefabCommands
    {
        private const string RevertUndoName = "Revert Selected";
        private const string ResetOverridesUndoName = "Reset Child Transform Overrides";

        /// <summary>True when the object is, or is inside, a prefab instance (not a prefab asset itself).</summary>
        public static bool IsInstance(GameObject? go)
        {
            return go != null && OutermostRoot(go) != null;
        }

        /// <summary>
        /// Applies every override of each target's outermost prefab instance to its source prefab asset, then
        /// saves the assets. Targets that are not in an instance are skipped.
        /// </summary>
        /// <returns>The asset path of each prefab that was applied to.</returns>
        public static List<string> Apply(IEnumerable<GameObject?> targets)
        {
            List<string> applied = new List<string>();
            foreach (GameObject root in OutermostRoots(targets))
            {
                GameObject? source = PrefabUtility.GetCorrespondingObjectFromSource(root);
                if (source == null)
                {
                    Debug.LogWarning($"Can't apply '{root.name}': its source prefab is missing.", root);
                    continue;
                }

                PrefabUtility.ApplyPrefabInstance(root, InteractionMode.UserAction);
                applied.Add(AssetDatabase.GetAssetPath(source));
            }

            AssetDatabase.SaveAssets();
            return applied;
        }

        /// <summary>
        /// Reverts every override of each target's outermost prefab instance, except that the root keeps its local
        /// position, rotation and scale. One undo step.
        /// </summary>
        /// <returns>How many instances were reverted.</returns>
        public static int Revert(IEnumerable<GameObject?> targets)
        {
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            int count = 0;
            foreach (GameObject root in OutermostRoots(targets))
            {
                Transform transform = root.transform;
                Vector3 position = transform.localPosition;
                Quaternion rotation = transform.localRotation;
                Vector3 scale = transform.localScale;
                PrefabUtility.RevertPrefabInstance(root, InteractionMode.UserAction);
                Undo.RecordObject(transform, RevertUndoName);
                transform.localPosition = position;
                transform.localRotation = rotation;
                transform.localScale = scale;
                count++;
            }

            Undo.SetCurrentGroupName(RevertUndoName);
            Undo.CollapseUndoOperations(undoGroup);
            return count;
        }

        /// <summary>
        /// Unpacks each target's outermost prefab instance completely (nested prefabs too) so it is plain scene
        /// objects. The objects stay the same, so references and hierarchy position are kept.
        /// </summary>
        /// <returns>The roots that were unpacked.</returns>
        public static List<GameObject> BreakInstances(IEnumerable<GameObject?> targets)
        {
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            List<GameObject> broken = OutermostRoots(targets);
            foreach (GameObject root in broken)
            {
                PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.UserAction);
            }

            Undo.SetCurrentGroupName("Really Break Prefab Instance");
            Undo.CollapseUndoOperations(undoGroup);
            return broken;
        }

        /// <summary>The source prefab asset object of an instance object, or null when it is not an instance.</summary>
        public static Object? FindSourcePrefab(GameObject? instance)
        {
            return IsInstance(instance) ? PrefabUtility.GetCorrespondingObjectFromSource(instance) : null;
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

        private static List<GameObject> OutermostRoots(IEnumerable<GameObject?> targets)
        {
            List<GameObject> roots = new List<GameObject>();
            foreach (GameObject? target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                GameObject? root = OutermostRoot(target);
                if (root != null && !roots.Contains(root))
                {
                    roots.Add(root);
                }
            }

            return roots;
        }
    }
}
