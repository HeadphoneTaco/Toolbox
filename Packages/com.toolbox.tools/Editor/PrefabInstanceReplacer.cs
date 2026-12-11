#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Replaces (or appends a copy beside) scene objects with an instance of a prefab asset, keeping
    /// local position, rotation, scale, icon, parent and sibling order, as one undo step. Rebuilt from
    /// CoreUtils ReplacePrefabInstance; takes the prefab and targets as arguments so it can be tested.
    /// </summary>
    public static class PrefabInstanceReplacer
    {
        /// <summary>
        /// Splits a selection into the one prefab asset and the scene objects. Returns false unless the
        /// selection holds exactly one prefab asset and at least one scene object and nothing else.
        /// </summary>
        public static bool TrySplitSelection(IReadOnlyList<GameObject?> selection, out GameObject? prefab, out List<GameObject> sceneObjects)
        {
            prefab = null;
            sceneObjects = new List<GameObject>();

            int prefabCount = 0;
            foreach (GameObject? go in selection)
            {
                if (go == null)
                {
                    continue;
                }

                if (IsPrefabAsset(go))
                {
                    prefabCount++;
                    prefab = go;
                }
                else if (IsSceneObject(go))
                {
                    sceneObjects.Add(go);
                }
            }

            // Anything that is neither (a non-prefab asset, a model sub-object) makes the selection invalid.
            if (prefabCount != 1 || sceneObjects.Count == 0 || sceneObjects.Count + 1 != selection.Count)
            {
                prefab = null;
                sceneObjects.Clear();
                return false;
            }

            return true;
        }

        /// <summary>True for the root of a prefab, variant or model asset (not an instance of one).</summary>
        public static bool IsPrefabAsset(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            PrefabAssetType type = PrefabUtility.GetPrefabAssetType(go);
            bool prefabType = type == PrefabAssetType.Model || type == PrefabAssetType.Regular || type == PrefabAssetType.Variant;
            return prefabType
                && PrefabUtility.GetPrefabInstanceStatus(go) == PrefabInstanceStatus.NotAPrefab
                && !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(go));
        }

        /// <summary>True for an object that lives in a loaded scene (not an asset).</summary>
        public static bool IsSceneObject(GameObject go)
        {
            return go != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(go)) && go.scene.IsValid();
        }

        /// <summary>
        /// Instantiates <paramref name="prefab"/> next to each target, copying its local transform and sibling
        /// position (instance goes just after the target). With <paramref name="deleteOriginals"/> the targets are
        /// then destroyed, so the instance takes the target's place. All of it is one undo step. Returns the new
        /// instances; returns an empty list and changes nothing when the prefab is missing or not a prefab asset.
        /// Instances are named after the prefab, as in CoreUtils.
        /// </summary>
        public static IReadOnlyList<GameObject> Replace(GameObject? prefab, IReadOnlyList<GameObject?> targets, bool deleteOriginals)
        {
            List<GameObject> created = new List<GameObject>();

            if (prefab == null || !IsPrefabAsset(prefab))
            {
                Debug.LogWarning("Replace Prefab Instance: no prefab asset to instantiate; nothing changed.");
                return created;
            }

            List<GameObject> valid = FilterTargets(targets, deleteOriginals);
            if (valid.Count == 0)
            {
                Debug.LogWarning("Replace Prefab Instance: no usable scene objects to replace; nothing changed.");
                return created;
            }

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(deleteOriginals
                ? $"Replace {valid.Count} objects with {prefab.name}"
                : $"Append {prefab.name} to {valid.Count} objects");
            int undoGroupIndex = Undo.GetCurrentGroup();

            List<GameObject> replaced = new List<GameObject>();
            foreach (GameObject go in valid)
            {
                Transform? parent = go.transform.parent;
                int siblingIndex = go.transform.GetSiblingIndex();

                GameObject? instance = parent != null
                    ? PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject
                    : PrefabUtility.InstantiatePrefab(prefab, go.scene) as GameObject;

                if (instance == null)
                {
                    Debug.LogWarning($"Failed to replace {go.name} with {prefab.name}", go);
                    continue;
                }

                // Place and size the instance before registering it: Undo stores the object as it is at
                // registration, and Redo recreates it from that state (CoreUtils used this order too).
                instance.transform.SetSiblingIndex(siblingIndex + 1);
                instance.transform.localPosition = go.transform.localPosition;
                instance.transform.localRotation = go.transform.localRotation;
                instance.transform.localScale = go.transform.localScale;

                // Only the target's own icon; with none, the instance keeps the prefab's icon.
                Texture2D? icon = EditorGUIUtility.GetIconForObject(go);
                if (icon != null)
                {
                    EditorGUIUtility.SetIconForObject(instance, icon);
                }

                Undo.RegisterCreatedObjectUndo(instance, "Instantiated replacement prefab");
                created.Add(instance);
                replaced.Add(go);
            }

            if (deleteOriginals)
            {
                foreach (GameObject go in replaced)
                {
                    Undo.DestroyObjectImmediate(go);
                }
            }

            Undo.CollapseUndoOperations(undoGroupIndex);
            return created;
        }

        // Drops nulls, assets, duplicates, children of other targets (they go with their parent) and, when
        // deleting, parts of a prefab instance (Unity cannot destroy those).
        private static List<GameObject> FilterTargets(IReadOnlyList<GameObject?> targets, bool deleting)
        {
            HashSet<GameObject> set = new HashSet<GameObject>();
            foreach (GameObject? go in targets)
            {
                if (go != null && IsSceneObject(go))
                {
                    set.Add(go);
                }
            }

            List<GameObject> result = new List<GameObject>();
            HashSet<GameObject> seen = new HashSet<GameObject>();
            foreach (GameObject? go in targets)
            {
                if (go == null || !set.Contains(go) || !seen.Add(go))
                {
                    continue;
                }

                if (deleting && HasTargetAncestor(go, set))
                {
                    continue;
                }

                if (deleting && PrefabUtility.IsPartOfPrefabInstance(go) && !PrefabUtility.IsOutermostPrefabInstanceRoot(go))
                {
                    Debug.LogWarning($"Cannot replace {go.name}: it is part of a prefab instance. Unpack the instance first.", go);
                    continue;
                }

                result.Add(go);
            }

            return result;
        }

        private static bool HasTargetAncestor(GameObject go, HashSet<GameObject> set)
        {
            for (Transform? t = go.transform.parent; t != null; t = t.parent)
            {
                if (set.Contains(t.gameObject))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
