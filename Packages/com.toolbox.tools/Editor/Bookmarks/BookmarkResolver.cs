#nullable enable
using System;
using System.IO;
using Toolbox.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>Creates bookmarks from objects, and resolves them back to assets and scene objects.</summary>
    public static class BookmarkResolver
    {
        /// <summary>Makes a bookmark for a project asset or scene GameObject. Returns null with the reason in <paramref name="error"/> when it can't.</summary>
        public static ObjectBookmark? Create(Object? obj, out string? error)
        {
            error = null;
            if (obj == null)
            {
                error = "Nothing to bookmark.";
                return null;
            }

            if (EditorUtility.IsPersistent(obj))
            {
                string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(obj));
                if (string.IsNullOrEmpty(guid))
                {
                    error = "'" + obj.name + "' is not an asset in the project, so it can't be bookmarked.";
                    return null;
                }

                return ObjectBookmark.ForAsset(guid);
            }

            GameObject? go = obj as GameObject;
            if (go != null)
            {
                return ObjectBookmark.ForSceneObject(go.FullName(Core.FullName.Parts.FullScenePath), go.scene.path);
            }

            error = "Can't create a bookmark for a scene object that isn't a GameObject.";
            return null;
        }

        /// <summary>The project path of the asset with this GUID, or an empty string when it no longer exists.</summary>
        public static string ResolveAssetPath(string guid)
        {
            if (string.IsNullOrEmpty(guid))
            {
                return string.Empty;
            }

            // The GUID lookup can keep answering with the old path for a moment after the asset is deleted, so check the path still holds an asset.
            string path = AssetDatabase.GUIDToAssetPath(guid);
            return !string.IsNullOrEmpty(path) && AssetDatabase.GetMainAssetTypeAtPath(path) != null ? path : string.Empty;
        }

        /// <summary>
        /// Finds the scene object at this hierarchy path ("Root/Child/Leaf") in the loaded scenes, or null when there is none.
        /// With a scene asset path ("" for a scene that was never saved) only that scene is searched; with null every loaded scene is,
        /// and the first match in the first scene wins.
        /// </summary>
        public static GameObject? ResolveSceneObject(string path, string? scenePath = null)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);

                // GetRootGameObjects throws for a scene that is open in the Hierarchy but not loaded.
                if (!scene.isLoaded)
                {
                    continue;
                }

                if (scenePath != null && scene.path != scenePath)
                {
                    continue;
                }

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    Transform? found = FindByPath(root.transform, path);
                    if (found != null)
                    {
                        return found.gameObject;
                    }
                }
            }

            return null;
        }

        /// <summary>The text shown on a bookmark's button: the asset path or scene path, or "Missing: ..." for a deleted asset.</summary>
        public static string GetDisplayName(ObjectBookmark bookmark)
        {
            if (bookmark.Kind == BookmarkKind.SceneObject)
            {
                return bookmark.ScenePath == null ? bookmark.Reference : SceneName(bookmark.ScenePath) + "/" + bookmark.Reference;
            }

            string assetPath = ResolveAssetPath(bookmark.Reference);
            if (!string.IsNullOrEmpty(assetPath))
            {
                return assetPath;
            }

            string shortGuid = bookmark.Reference.Length > 7 ? bookmark.Reference.Substring(0, 7) : bookmark.Reference;
            return "Missing: " + shortGuid + "...";
        }

        /// <summary>A scene's file name without ".unity", or "Untitled" (the Hierarchy's name) for a scene that was never saved.</summary>
        public static string SceneName(string sceneAssetPath)
        {
            string name = Path.GetFileNameWithoutExtension(sceneAssetPath);
            return string.IsNullOrEmpty(name) ? "Untitled" : name;
        }

        /// <summary>True when the bookmark still points at something that exists.</summary>
        public static bool Exists(ObjectBookmark bookmark)
        {
            return bookmark.Kind == BookmarkKind.SceneObject
                ? ResolveSceneObject(bookmark.Reference, bookmark.ScenePath) != null
                : !string.IsNullOrEmpty(ResolveAssetPath(bookmark.Reference));
        }

        /// <summary>Selects the bookmarked asset or scene object (and pings assets). Returns false when it no longer exists.</summary>
        public static bool Select(ObjectBookmark bookmark)
        {
            if (bookmark.Kind == BookmarkKind.SceneObject)
            {
                GameObject? go = ResolveSceneObject(bookmark.Reference, bookmark.ScenePath);
                if (go == null)
                {
                    return false;
                }

                Selection.activeObject = go;
                return true;
            }

            string assetPath = ResolveAssetPath(bookmark.Reference);
            Object? asset = string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadMainAssetAtPath(assetPath);
            if (asset == null)
            {
                return false;
            }

            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            return true;
        }

        /// <summary>Opens the bookmarked asset in its editor; a folder is shown in the file explorer. Returns false for a missing asset or a scene bookmark.</summary>
        public static bool OpenAsset(ObjectBookmark bookmark)
        {
            if (bookmark.Kind != BookmarkKind.Asset)
            {
                return false;
            }

            string assetPath = ResolveAssetPath(bookmark.Reference);
            if (string.IsNullOrEmpty(assetPath))
            {
                return false;
            }

            if (AssetDatabase.IsValidFolder(assetPath))
            {
                EditorUtility.RevealInFinder(assetPath);
                return true;
            }

            Object? asset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
            return asset != null && AssetDatabase.OpenAsset(asset);
        }

        /// <summary>True for a scene-object bookmark whose saved scene file still exists, loaded or not. Older bookmarks and never-saved scenes have no file to open.</summary>
        public static bool CanOpenScene(ObjectBookmark bookmark)
        {
            return bookmark.Kind == BookmarkKind.SceneObject
                && !string.IsNullOrEmpty(bookmark.ScenePath)
                && AssetDatabase.LoadAssetAtPath<SceneAsset>(bookmark.ScenePath) != null;
        }

        /// <summary>
        /// Opens the bookmark's scene as double-clicking the .unity file does: Unity first offers to save modified scenes, then the scene
        /// replaces the open ones. Returns false when there is no scene file to open or the person cancels the save prompt.
        /// </summary>
        public static bool OpenScene(ObjectBookmark bookmark)
        {
            if (!CanOpenScene(bookmark) || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return false;
            }

            return EditorSceneManager.OpenScene(bookmark.ScenePath!, OpenSceneMode.Single).IsValid();
        }

        private static Transform? FindByPath(Transform root, string path)
        {
            if (path == root.name)
            {
                return root;
            }

            string prefix = root.name + "/";
            if (!path.StartsWith(prefix, StringComparison.Ordinal))
            {
                return null;
            }

            string subPath = path.Substring(prefix.Length);
            for (int i = 0; i < root.childCount; i++)
            {
                Transform? found = FindByPath(root.GetChild(i), subPath);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
