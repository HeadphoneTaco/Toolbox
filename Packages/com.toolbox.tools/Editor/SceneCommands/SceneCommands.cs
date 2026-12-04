#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// The scene hierarchy commands (group, ungroup, zero, sort). Each takes its targets as arguments, so it can be
    /// tested without a selection. Each call is one undo step.
    /// </summary>
    public static class SceneCommands
    {
        internal const string GroupUndoName = "Group Selected Objects";
        internal const string UngroupUndoName = "Ungroup Selected Objects";
        internal const string ZeroUndoName = "Reset Transform, Keep Children In Place";
        internal const string ZeroToCenterUndoName = "Move Pivot To Children Center, Keep Children In Place";
        internal const string SortUndoName = "Sort Siblings By Name (One Level)";
        internal const string SortDeepUndoName = "Sort Siblings And Children By Name (All Levels)";

        /// <summary>
        /// Wraps the targets in a new empty object named "[active] Group", placed where the active target was.
        /// Targets whose ancestor is also a target stay with that ancestor. Children keep their world pose and
        /// their hierarchy order. A single target puts the group at its pivot; several put it at the centre of
        /// their renderers, or at the mean position when none has a renderer.
        /// </summary>
        /// <returns>The new group, or null when there was nothing to group.</returns>
        public static GameObject? Group(IReadOnlyList<Transform?> targets, Transform? active = null)
        {
            List<Transform> members = TopLevel(targets);
            if (members.Count == 0)
            {
                return null;
            }

            members.Sort(CompareHierarchyOrder);
            Transform anchor = active != null && members.Contains(active) ? active : members[0];

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            GameObject group = new GameObject(anchor.name + " Group");
            Undo.RegisterCreatedObjectUndo(group, GroupUndoName);
            group.transform.SetParent(anchor.parent, false);
            group.transform.SetSiblingIndex(anchor.GetSiblingIndex());
            group.transform.position = GroupPosition(members, anchor);
            foreach (Transform member in members)
            {
                Undo.SetTransformParent(member, group.transform, GroupUndoName);
            }

            FinishUndo(undoGroup, GroupUndoName);
            return group;
        }

        /// <summary>
        /// Moves the children of each target to the target's place in the hierarchy, in order and keeping their
        /// world pose, then deletes the target. A target without children is left alone.
        /// </summary>
        /// <returns>The objects to select afterwards: the moved children and the untouched childless targets.</returns>
        public static List<GameObject> Ungroup(IReadOnlyList<GameObject?> targets)
        {
            List<GameObject> selectables = new List<GameObject>();
            List<GameObject> deletables = new List<GameObject>();

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            foreach (GameObject? target in targets)
            {
                if (target == null || deletables.Contains(target))
                {
                    continue;
                }

                Transform group = target.transform;
                if (group.childCount == 0)
                {
                    selectables.Add(target);
                    continue;
                }

                Transform? parent = group.parent;
                int index = group.GetSiblingIndex();
                foreach (Transform child in ChildrenOf(group))
                {
                    Undo.SetTransformParent(child, parent, UngroupUndoName);
                    child.SetSiblingIndex(index);
                    index++;
                    selectables.Add(child.gameObject);
                }

                deletables.Add(target);
            }

            foreach (GameObject deletable in deletables)
            {
                selectables.Remove(deletable);
                Undo.DestroyObjectImmediate(deletable);
            }

            FinishUndo(undoGroup, UngroupUndoName);
            return selectables;
        }

        /// <summary>
        /// Resets each target's local position, rotation and scale (the scale reset is part of the command, not only
        /// position and rotation). Children keep their world position and rotation, and their scale too wherever
        /// they can be re-parented.
        /// </summary>
        public static void Zero(IReadOnlyList<Transform?> targets)
        {
            Reposition(targets, false, ZeroUndoName, t =>
            {
                t.localPosition = Vector3.zero;
                t.localRotation = Quaternion.identity;
                t.localScale = Vector3.one;
            });
        }

        /// <summary>
        /// Moves each target's pivot to the centre of the renderers below it, and resets its rotation and scale.
        /// Children keep their world pose. A target with no renderer below it keeps its position.
        /// </summary>
        public static void ZeroToChildrenCenter(IReadOnlyList<Transform?> targets)
        {
            Reposition(targets, true, ZeroToCenterUndoName, t =>
            {
                t.localRotation = Quaternion.identity;
                t.localScale = Vector3.one;
            });
        }

        /// <summary>
        /// Sorts the siblings of every target by name, one level only, each set of siblings on its own: children of
        /// one parent together, scene roots per scene. Equal names keep their order. Reordering below a parent can
        /// be undone.
        /// </summary>
        public static void SortSiblings(IReadOnlyList<Transform?> targets)
        {
            SortTargets(targets, false, SortUndoName);
        }

        /// <summary>
        /// Sorts the siblings of every target by name as <see cref="SortSiblings"/> does, then every level below each
        /// of those siblings (children, grandchildren, and so on, inactive objects included). Equal names keep their
        /// order. One undo step restores every level below a parent.
        /// </summary>
        public static void SortSiblingsAndChildren(IReadOnlyList<Transform?> targets)
        {
            SortTargets(targets, true, SortDeepUndoName);
        }

        private static void SortTargets(IReadOnlyList<Transform?> targets, bool allLevels, string undoName)
        {
            List<(Transform? Parent, Scene Scene)> done = new List<(Transform? Parent, Scene Scene)>();

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            foreach (Transform? target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                Transform? parent = target.parent;
                Scene scene = parent != null ? default : target.gameObject.scene;
                if (done.Contains((parent, scene)))
                {
                    continue;
                }

                done.Add((parent, scene));
                SortLevel(SiblingsOf(parent, scene), parent, allLevels, undoName);
            }

            FinishUndo(undoGroup, undoName);
        }

        private static void SortLevel(List<Transform> siblings, Transform? parent, bool allLevels, string undoName)
        {
            if (parent != null)
            {
                Undo.RegisterChildrenOrderUndo(parent, undoName);
            }

            // List.Sort is not stable, so ties are broken by the current index.
            List<Transform> sorted = new List<Transform>(siblings);
            sorted.Sort((a, b) =>
            {
                int byName = string.Compare(a.name, b.name, StringComparison.CurrentCulture);
                return byName != 0 ? byName : siblings.IndexOf(a).CompareTo(siblings.IndexOf(b));
            });
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].SetSiblingIndex(i);
            }

            if (!allLevels)
            {
                return;
            }

            foreach (Transform sibling in sorted)
            {
                if (sibling.childCount > 0)
                {
                    SortLevel(ChildrenOf(sibling), sibling, true, undoName);
                }
            }
        }

        private static void Reposition(IReadOnlyList<Transform?> targets, bool toCenter, string undoName, Action<Transform> reset)
        {
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            foreach (Transform? target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                Vector3 center = target.position;
                if (toCenter && TryGetRendererCenter(new[] { target }, out Vector3 found))
                {
                    center = found;
                }

                Undo.RecordObject(target, undoName);
                List<(Transform Child, Vector3 Position, Quaternion Rotation)> pinned =
                    new List<(Transform Child, Vector3 Position, Quaternion Rotation)>();
                List<Transform> children = ChildrenOf(target);
                foreach (Transform child in children)
                {
                    Undo.RecordObject(child, undoName);
                    if (CanReparent(child))
                    {
                        Undo.SetTransformParent(child, null, undoName);
                    }
                    else
                    {
                        pinned.Add((child, child.position, child.rotation));
                    }
                }

                if (toCenter)
                {
                    target.position = center;
                }

                reset(target);
                foreach (Transform child in children)
                {
                    if (child.parent == null)
                    {
                        Undo.SetTransformParent(child, target, undoName);
                    }
                }

                foreach ((Transform child, Vector3 position, Quaternion rotation) in pinned)
                {
                    child.position = position;
                    child.rotation = rotation;
                }
            }

            FinishUndo(undoGroup, undoName);
        }

        /// <summary>A child inside a prefab instance cannot be re-parented away from the instance.</summary>
        private static bool CanReparent(Transform child)
        {
            return !PrefabUtility.IsPartOfPrefabInstance(child)
                   || PrefabUtility.IsOutermostPrefabInstanceRoot(child.gameObject);
        }

        /// <summary>The centre of the bounds of every renderer below the transforms. False when there is none.</summary>
        internal static bool TryGetRendererCenter(IEnumerable<Transform> transforms, out Vector3 center)
        {
            bool found = false;
            Bounds bounds = new Bounds();
            foreach (Transform transform in transforms)
            {
                foreach (Renderer renderer in transform.GetComponentsInChildren<Renderer>())
                {
                    if (!found)
                    {
                        bounds = renderer.bounds;
                        found = true;
                    }
                    else
                    {
                        bounds.Encapsulate(renderer.bounds);
                    }
                }
            }

            center = bounds.center;
            return found;
        }

        private static Vector3 GroupPosition(List<Transform> members, Transform anchor)
        {
            if (members.Count == 1)
            {
                return anchor.position;
            }

            if (TryGetRendererCenter(members, out Vector3 center))
            {
                return center;
            }

            Vector3 sum = Vector3.zero;
            foreach (Transform member in members)
            {
                sum += member.position;
            }

            return sum / members.Count;
        }

        /// <summary>The distinct non-null targets that have no ancestor among the targets.</summary>
        private static List<Transform> TopLevel(IReadOnlyList<Transform?> targets)
        {
            List<Transform> distinct = new List<Transform>();
            foreach (Transform? target in targets)
            {
                if (target != null && !distinct.Contains(target))
                {
                    distinct.Add(target);
                }
            }

            List<Transform> result = new List<Transform>();
            foreach (Transform candidate in distinct)
            {
                bool covered = false;
                foreach (Transform other in distinct)
                {
                    if (other != candidate && candidate.IsChildOf(other))
                    {
                        covered = true;
                        break;
                    }
                }

                if (!covered)
                {
                    result.Add(candidate);
                }
            }

            return result;
        }

        /// <summary>Orders transforms the way the Hierarchy shows them, top to bottom.</summary>
        private static int CompareHierarchyOrder(Transform a, Transform b)
        {
            List<int> pathA = IndexPath(a);
            List<int> pathB = IndexPath(b);
            int length = Math.Min(pathA.Count, pathB.Count);
            for (int i = 0; i < length; i++)
            {
                int compared = pathA[i].CompareTo(pathB[i]);
                if (compared != 0)
                {
                    return compared;
                }
            }

            return pathA.Count.CompareTo(pathB.Count);
        }

        private static List<int> IndexPath(Transform t)
        {
            List<int> path = new List<int>();
            for (Transform? current = t; current != null; current = current.parent)
            {
                path.Insert(0, current.GetSiblingIndex());
            }

            path.Insert(0, t.gameObject.scene.handle);
            return path;
        }

        private static List<Transform> ChildrenOf(Transform parent)
        {
            List<Transform> children = new List<Transform>(parent.childCount);
            for (int i = 0; i < parent.childCount; i++)
            {
                children.Add(parent.GetChild(i));
            }

            return children;
        }

        private static List<Transform> SiblingsOf(Transform? parent, Scene scene)
        {
            if (parent != null)
            {
                return ChildrenOf(parent);
            }

            List<Transform> roots = new List<Transform>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                roots.Add(root.transform);
            }

            return roots;
        }

        private static void FinishUndo(int undoGroup, string name)
        {
            Undo.SetCurrentGroupName(name);
            Undo.CollapseUndoOperations(undoGroup);
        }
    }
}
