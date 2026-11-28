#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>The Tools menu entries for the scene editing commands. Only reads the selection; the work is in the command classes.</summary>
    internal static class SceneCommandMenu
    {
        private const SelectionMode EditableScene = SelectionMode.Editable | SelectionMode.ExcludePrefab;

        private static Transform[] SelectedTransforms => Selection.GetFiltered<Transform>(EditableScene);

        private static GameObject[] SelectedObjects => Selection.GetFiltered<GameObject>(EditableScene);

        private static bool AnyInstance => SelectedObjects.Any(PrefabCommands.IsInstance);

        [MenuItem(ToolsMenuPaths.Group, true, ToolsMenuPaths.Priority)]
        private static bool CanGroup() => SelectedTransforms.Length > 0;

        [MenuItem(ToolsMenuPaths.Group, false, ToolsMenuPaths.Priority)]
        private static void Group()
        {
            GameObject? group = SceneCommands.Group(SelectedTransforms, Selection.activeTransform);
            if (group != null)
            {
                Selection.activeGameObject = group;
            }
        }

        [MenuItem(ToolsMenuPaths.Ungroup, true, ToolsMenuPaths.Priority)]
        private static bool CanUngroup() => SelectedTransforms.Length > 0;

        [MenuItem(ToolsMenuPaths.Ungroup, false, ToolsMenuPaths.Priority)]
        private static void Ungroup()
        {
            List<GameObject> selectables = SceneCommands.Ungroup(SelectedObjects);
            Selection.objects = selectables.ToArray();
        }

        [MenuItem(ToolsMenuPaths.Zero, true, ToolsMenuPaths.Priority)]
        private static bool CanZero() => SelectedTransforms.Length > 0;

        /// <summary>
        /// Resets the selected objects' local position, rotation AND scale to identity (CoreUtils' docs only
        /// mentioned position and rotation). Children keep their world position.
        /// </summary>
        [MenuItem(ToolsMenuPaths.Zero, false, ToolsMenuPaths.Priority)]
        private static void Zero() => SceneCommands.Zero(SelectedTransforms);

        [MenuItem(ToolsMenuPaths.ZeroToCenter, true, ToolsMenuPaths.Priority)]
        private static bool CanZeroToCenter() => SelectedTransforms.Length > 0;

        [MenuItem(ToolsMenuPaths.ZeroToCenter, false, ToolsMenuPaths.Priority)]
        private static void ZeroToCenter() => SceneCommands.ZeroToChildrenCenter(SelectedTransforms);

        [MenuItem(ToolsMenuPaths.SortSiblings, true, ToolsMenuPaths.Priority)]
        private static bool CanSortSiblings() => SelectedTransforms.Length > 0;

        [MenuItem(ToolsMenuPaths.SortSiblings, false, ToolsMenuPaths.Priority)]
        private static void SortSiblings() => SceneCommands.SortSiblings(SelectedTransforms);

        [MenuItem(ToolsMenuPaths.Apply, true, ToolsMenuPaths.Priority)]
        private static bool CanApply() => AnyInstance;

        [MenuItem(ToolsMenuPaths.Apply, false, ToolsMenuPaths.Priority)]
        private static void Apply()
        {
            List<string> applied = PrefabCommands.Apply(SelectedObjects);
            Debug.Log($"Applied changes to {applied.Count} prefabs.\n{string.Join("\n", applied)}");
        }

        [MenuItem(ToolsMenuPaths.Revert, true, ToolsMenuPaths.Priority)]
        private static bool CanRevert() => AnyInstance;

        [MenuItem(ToolsMenuPaths.Revert, false, ToolsMenuPaths.Priority)]
        private static void Revert() => PrefabCommands.Revert(SelectedObjects);

        [MenuItem(ToolsMenuPaths.BreakPrefab, true, ToolsMenuPaths.Priority)]
        private static bool CanBreakPrefab() => AnyInstance;

        [MenuItem(ToolsMenuPaths.BreakPrefab, false, ToolsMenuPaths.Priority)]
        private static void BreakPrefab()
        {
            foreach (GameObject root in PrefabCommands.BreakInstances(SelectedObjects))
            {
                Debug.Log($"We broke {root.name} for realsies.", root);
            }
        }

        [MenuItem(ToolsMenuPaths.SelectSourcePrefab, true, ToolsMenuPaths.Priority)]
        private static bool CanSelectSourcePrefab() => AnyInstance;

        [MenuItem(ToolsMenuPaths.SelectSourcePrefab, false, ToolsMenuPaths.Priority)]
        private static void SelectSourcePrefab()
        {
            Object? prefab = PrefabCommands.FindSourcePrefab(Selection.activeGameObject);
            if (prefab == null)
            {
                return;
            }

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
        }

        [MenuItem(ToolsMenuPaths.ResetChildTransformOverrides, true, ToolsMenuPaths.Priority)]
        private static bool CanResetOverrides() => AnyInstance;

        [MenuItem(ToolsMenuPaths.ResetChildTransformOverrides, false, ToolsMenuPaths.Priority)]
        private static void ResetOverrides() => PrefabCommands.ResetTransformOverrides(SelectedTransforms);

        [MenuItem(ToolsMenuPaths.SaveProject, false, ToolsMenuPaths.CommandPriority)]
        private static void SaveProject() => ProjectCommands.SaveProject();
    }
}
