#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>Removes missing scripts found by <see cref="MissingScriptFinder"/>. No window needed.</summary>
    public static class MissingScriptRemover
    {
        public const string UndoName = "Clear Missing Scripts";

        /// <summary>
        /// Removes the missing scripts below the scene roots in <paramref name="report"/> as one undo step named
        /// <see cref="UndoName"/>. Returns how many components were removed.
        /// </summary>
        public static int RemoveFromScene(MissingScriptReport report)
        {
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            int removed = 0;
            foreach (MissingScriptRoot root in report.Roots)
            {
                if (root.Root == null)
                {
                    continue;
                }

                foreach (Transform transform in root.Root.GetComponentsInChildren<Transform>(true))
                {
                    GameObject go = transform.gameObject;
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) == 0)
                    {
                        continue;
                    }

                    Undo.RegisterFullObjectHierarchyUndo(go, UndoName);
                    removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                    EditorUtility.SetDirty(go);
                }
            }

            Undo.SetCurrentGroupName(UndoName);
            Undo.CollapseUndoOperations(group);
            return removed;
        }

        /// <summary>
        /// Removes the missing scripts from the prefab assets in <paramref name="report"/> and saves each prefab. Prefabs
        /// outside <c>Assets/</c> (packages) cannot be saved and are returned in <paramref name="skipped"/>.
        /// </summary>
        public static int RemoveFromPrefabs(MissingScriptReport report, out List<string> skipped)
        {
            skipped = new List<string>();
            int removed = 0;
            foreach (MissingScriptRoot root in report.Roots)
            {
                string? path = root.AssetPath;
                if (path is not { Length: > 0 })
                {
                    continue;
                }

                if (!path.StartsWith("Assets/"))
                {
                    skipped.Add(path);
                    continue;
                }

                GameObject contents = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    foreach (Transform transform in contents.GetComponentsInChildren<Transform>(true))
                    {
                        removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(transform.gameObject);
                    }

                    PrefabUtility.SaveAsPrefabAsset(contents, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(contents);
                }
            }

            AssetDatabase.SaveAssets();
            return removed;
        }
    }
}
