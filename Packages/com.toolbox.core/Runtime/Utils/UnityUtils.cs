#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>Static helpers for destroying objects, finding types, paths, cameras, bounds and waiting.</summary>
    public static class UnityUtils
    {
        public enum BoundsType
        {
            All,
            Collider,
            Renderer
        }

        private static Camera? _camera;
        private static Transform? _cameraTransform;

        /// <summary>Destroys the game object of the thing (immediately when not playing).</summary>
        public static void DestroyObject(Object? obj)
        {
            DestroyObject(obj, 0);
        }

        /// <summary>
        /// Destroys the game object of the thing, choosing Destroy or DestroyImmediate by whether the game is playing.
        /// </summary>
        /// <param name="obj">The game object, or a component of the game object, to destroy.</param>
        /// <param name="life">An optional delay in seconds. Only used while playing.</param>
        public static void DestroyObject(Object? obj, float life)
        {
            GameObject? go = GetGameObject(obj);

            if (!go)
            {
                return;
            }

            if (Application.isPlaying)
            {
                if (life > 0)
                {
                    Object.Destroy(go, life);
                }
                else
                {
                    Object.Destroy(go);
                }
            }
            else
            {
                Object.DestroyImmediate(go);
            }
        }

        /// <summary>Destroys a component, choosing Destroy or DestroyImmediate by whether the game is playing.</summary>
        public static void DestroyComponent(Component? component)
        {
            if (!component)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(component);
            }
            else
            {
                Object.DestroyImmediate(component);
            }
        }

        /// <summary>Exits play mode in the editor; in a build, ends the process (CoreUtils' workaround for a crash on quit).</summary>
        public static void Quit()
        {
#if UNITY_EDITOR
            // EditorApplication only exists in the editor, so this stays behind UNITY_EDITOR as in CoreUtils.
            if (Application.isEditor)
            {
                EditorApplication.ExitPlaymode();
                return;
            }
#endif
            // Application.Quit(); is skipped on purpose: work around a crash on quit.
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        /// <summary>Gets the instantiable types in the loaded assemblies that derive from <typeparamref name="T"/>.</summary>
        public static List<Type> GetChildTypes<T>()
        {
            List<Type> derivedTypes = new List<Type>();

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if (typeof(T).IsAssignableFrom(type) && type != typeof(T) && !type.IsAbstract)
                    {
                        derivedTypes.Add(type);
                    }
                }
            }

            return derivedTypes;
        }

        /// <summary>
        /// Gets the relative path from one path to another. When the start path is an existing folder the result is
        /// relative to that folder, otherwise relative to the start file. Returns null for an empty argument.
        /// </summary>
        public static string? GetRelativePath(string? startPath, string? targetPath)
        {
            if (targetPath.IsNullOrEmpty() || startPath.IsNullOrEmpty())
            {
                return null;
            }

            if (Directory.Exists(startPath))
            {
                return GetRelativePath(new DirectoryInfo(startPath), new FileInfo(targetPath));
            }

            return GetRelativePath(new FileInfo(startPath), new FileInfo(targetPath));
        }

        /// <summary>Gets the relative path from one file or folder to another.</summary>
        public static string GetRelativePath(FileSystemInfo start, FileSystemInfo target)
        {
            Uri targetUri = new Uri(target.FullName);
            Uri startUri;

            if (start is FileInfo)
            {
                startUri = new Uri(start.FullName);
            }
            else
            {
                string folderName = start.FullName;

                if (!folderName.EndsWith(Path.DirectorySeparatorChar.ToString()))
                {
                    folderName += Path.DirectorySeparatorChar;
                }

                startUri = new Uri(folderName);
            }

            Uri relativeUri = startUri.MakeRelativeUri(targetUri);

            return Uri.UnescapeDataString(NormalizePath(relativeUri.ToString()));
        }

        private static string NormalizePath(string path)
        {
            return path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
        }

        /// <summary>Creates all necessary folders for the given path. Same as <see cref="FileUtils.CreateFoldersFor"/>.</summary>
        public static void CreateFoldersFor(string? path)
        {
            FileUtils.CreateFoldersFor(path);
        }

        /// <summary>Gets the game object of a game object, component or transform, or null.</summary>
        public static GameObject? GetGameObject(Object? thing)
        {
            Transform? t = thing as Transform;
            if (t)
            {
                return t!.gameObject;
            }

            Component? c = thing as Component;
            if (c)
            {
                return c!.gameObject;
            }

            GameObject? go = thing as GameObject;
            if (go)
            {
                return go;
            }

            return null;
        }

        /// <summary>Gets the transform of a game object, component or transform, or null.</summary>
        public static Transform? GetTransform(Object? thing)
        {
            Transform? t = thing as Transform;
            if (t)
            {
                return t;
            }

            Component? c = thing as Component;
            if (c)
            {
                return c!.transform;
            }

            GameObject? go = thing as GameObject;
            if (go)
            {
                return go!.transform;
            }

            return null;
        }

        /// <summary>Depth-first search for a transform with the given name, starting at <paramref name="node"/>.</summary>
        public static Transform? FindRecursive(Transform node, string searchName)
        {
            if (node.name == searchName)
            {
                return node;
            }

            for (int i = 0; i < node.childCount; i++)
            {
                Transform? foundInChild = FindRecursive(node.GetChild(i), searchName);
                if (foundInChild != null)
                {
                    return foundInChild;
                }
            }

            return null;
        }

        /// <summary>The path of unique names (name plus sibling index) from <paramref name="root"/> down to the target.</summary>
        public static string GetPath(GameObject root, Component target)
        {
            return GetPath(root.transform, target.transform);
        }

        private static string GetPath(Transform root, Transform target)
        {
            Transform t = target;
            string path = t.FullName(FullName.Parts.UniqueName);

            while (t.parent && t != root)
            {
                t = t.parent;
                path = string.Format("{0}/{1}", t.FullName(FullName.Parts.UniqueName), path);
            }

            if (root && t != root)
            {
                throw new Exception("Couldn't find " + target.name + " under " + root.name);
            }

            return path;
        }

        /// <summary>Unparents each thing, returning a map from each to its previous parent for <see cref="Readopt{T}"/>.</summary>
        public static Dictionary<T, Transform?> Orphan<T>(IEnumerable<T> things) where T : Object
        {
            Dictionary<T, Transform?> orphans = new Dictionary<T, Transform?>();
            foreach (T thing in things)
            {
                Transform? t = GetTransform(thing);

                if (!t)
                {
                    continue;
                }

                orphans[thing] = t!.parent;
                t.SetParent(null);
            }

            return orphans;
        }

        /// <summary>Re-parents things unparented by <see cref="Orphan{T}"/>.</summary>
        public static void Readopt<T>(Dictionary<T, Transform?> orphans) where T : Object
        {
            List<KeyValuePair<T, Transform?>> active = orphans.Where(kvp => kvp.Key && kvp.Value).ToList();

            foreach (KeyValuePair<T, Transform?> kvp in active)
            {
                Transform? t = GetTransform(kvp.Key);
                // CoreUtils called kvp.Value.SetParent(t), which parented the old parent under the thing instead of restoring it.
                t!.SetParent(kvp.Value);
            }
        }

        /// <summary>
        /// The camera used by the helpers. Defaults to the first enabled camera, then Camera.main, then
        /// Camera.current, then any camera. Setting a null or destroyed camera is ignored.
        /// </summary>
        public static Camera? Camera
        {
            get
            {
                if (_camera == null)
                {
                    _camera = Camera.allCameras.FirstOrDefault(c => c.enabled);

                    // CoreUtils chained these as 'else if' on the same test, so only Camera.main was ever tried.
                    // Each fallback now runs in turn.
                    if (!_camera)
                    {
                        _camera = Camera.main;
                    }

                    if (!_camera)
                    {
                        _camera = Camera.current;
                    }

                    if (!_camera)
                    {
                        _camera = Camera.allCameras.FirstOrDefault();
                    }
                }

                return _camera;
            }
            set
            {
                if (!value)
                {
                    return;
                }

                _camera = value;
                _cameraTransform = value!.transform;
            }
        }

        public static Transform? CameraTransform
        {
            get
            {
                if (_cameraTransform == null)
                {
                    Camera? camera = Camera;
                    if (camera != null)
                    {
                        _cameraTransform = camera.transform;
                    }
                }

                return _cameraTransform;
            }
        }

        public static void SetUtilCamera(Camera c)
        {
            _camera = c;
            _cameraTransform = c.transform;
        }

        /// <summary>True when the world position is inside the util camera's viewport and in front of it.</summary>
        public static bool OnCamera(Vector3 worldPosition)
        {
            Vector3 viewPos = Camera!.WorldToViewportPoint(worldPosition);
            return viewPos.x >= 0 && viewPos.x <= 1 && viewPos.y >= 0 && viewPos.y <= 1 && viewPos.z > 0;
        }

        public static Vector3 GetCenter(params Transform[] components)
        {
            return GetBoundsOfChildren(components).center;
        }

        private static Bounds GetBoundsOfChildren(Transform[] components)
        {
            bool foundBounds = false;
            Bounds bounds = new Bounds();

            foreach (Transform component in components)
            {
                foreach (Renderer r in component.GetComponentsInChildren<Renderer>())
                {
                    if (!foundBounds)
                    {
                        foundBounds = true;
                        bounds = r.bounds;
                    }
                    else
                    {
                        bounds.Encapsulate(r.bounds);
                    }
                }
            }

            foreach (Transform component in components)
            {
                foreach (Collider c in component.GetComponentsInChildren<Collider>())
                {
                    if (!foundBounds)
                    {
                        foundBounds = true;
                        bounds = c.bounds;
                    }
                    else
                    {
                        bounds.Encapsulate(c.bounds);
                    }
                }
            }

            if (foundBounds)
            {
                return bounds;
            }

            foreach (Transform component in components)
            {
                Bounds b = new Bounds(component.position, Vector3.one);
                if (!foundBounds)
                {
                    foundBounds = true;
                    bounds = b;
                }
                else
                {
                    bounds.Encapsulate(b);
                }
            }

            return bounds;
        }

        /// <summary>The combined bounds of the colliders and/or renderers under a transform.</summary>
        public static Bounds GetBounds(Transform transform, BoundsType type = BoundsType.All, Collider? excludedCollider = null, Transform? excludedChild = null, Func<Renderer, bool>? canUseRenderer = null)
        {
            if (!transform)
            {
                return new Bounds();
            }

            Bounds bounds = new Bounds { center = transform.position, size = Vector3.zero };

            // If the object is offset inside of the prefab, the center of the first bounds found is the right one.
            bool centerSet = false;

            if (type == BoundsType.All || type == BoundsType.Collider)
            {
                Collider[] colliders = transform.GetComponentsInChildren<Collider>();
                foreach (Collider c in colliders)
                {
                    if (c != excludedCollider && !c.isTrigger && c.transform != excludedChild)
                    {
                        CheckCenter(ref bounds, ref centerSet, c.bounds);
                        bounds.Encapsulate(c.bounds);
                    }
                }
            }

            if (type == BoundsType.All || type == BoundsType.Renderer)
            {
                Renderer[] renderers = transform.GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                {
                    if (canUseRenderer != null && !canUseRenderer(renderer))
                    {
                        continue;
                    }

                    if (excludedChild != null && renderer.transform.IsChildOf(excludedChild))
                    {
                        continue;
                    }

                    CheckCenter(ref bounds, ref centerSet, renderer.bounds);
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return bounds;
        }

        private static void CheckCenter(ref Bounds bounds, ref bool centerSet, Bounds candidate)
        {
            if (!centerSet)
            {
                bounds.center = candidate.center;
                centerSet = true;
            }
        }

        /// <summary>Runs <paramref name="action"/> on the target's coroutine once <paramref name="test"/> returns true.</summary>
        public static void WaitUntil(Func<bool> test, Action? action, MonoBehaviour target)
        {
            target.StartCoroutine(WaitUntilRoutine(test, action));
        }

        private static IEnumerator WaitUntilRoutine(Func<bool> test, Action? action)
        {
            if (action == null)
            {
                Debug.LogError("No action found.");
                yield break;
            }

            yield return new WaitUntil(test);

            action();
        }

        /// <summary>Runs <paramref name="action"/> on the target's coroutine once <paramref name="test"/> returns false.</summary>
        public static void WaitWhile(Func<bool> test, Action? action, MonoBehaviour target)
        {
            target.StartCoroutine(WaitWhileRoutine(test, action));
        }

        private static IEnumerator WaitWhileRoutine(Func<bool> test, Action? action)
        {
            if (action == null)
            {
                Debug.LogError("No action found.");
                yield break;
            }

            yield return new WaitWhile(test);

            action();
        }

        /// <summary>The root game objects of every loaded scene.</summary>
        public static List<GameObject> GetRootObjects()
        {
            List<GameObject> gos = new List<GameObject>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                gos.AddRange(scene.GetRootGameObjects());
            }

            return gos;
        }

        public static T GetOrInstantiate<T>(ref T existing, T prefab) where T : Object
        {
            return GetOrSet(ref existing, () => Object.Instantiate(prefab));
        }

        public static T GetOrInstantiate<T>(ref T existing) where T : ScriptableObject
        {
            return GetOrSet(ref existing, ScriptableObject.CreateInstance<T>);
        }

        /// <summary>Returns the field, first assigning it from <paramref name="assignFunc"/> when it is null or a destroyed Unity object.</summary>
        public static T GetOrSet<T>(ref T field, Func<T> assignFunc)
        {
            if (field == null || field.Equals(null))
            {
                field = assignFunc();
            }

            return field;
        }

        public static int Mod(int a, int b)
        {
            return (a % b + b) % b;
        }

        /// <summary>Parses text such as <c>(x:50.00, y:50.00, width:1920.00, height:1080.00)</c> into a rect.</summary>
        public static bool TryParse(string rectString, out Rect rect)
        {
            Regex regex = new Regex(@"\(?\s*?x\s*\:\s*(?'x'\d+(\.\d+)?)\s*,\s*y\s*\:\s*(?'y'\d+(\.\d+)?)\s*,\s*width\s*\:\s*(?'width'\d+(\.\d+)?)\s*,\s*height\s*\:\s*(?'height'\d+(\.\d+)?)\)?");
            Match match = regex.Match(rectString);
            if (match.Success
                && float.TryParse(match.Groups["x"].Value, out float x)
                && float.TryParse(match.Groups["y"].Value, out float y)
                && float.TryParse(match.Groups["width"].Value, out float width)
                && float.TryParse(match.Groups["height"].Value, out float height))
            {
                rect = new Rect(x, y, width, height);
                return true;
            }

            rect = Rect.zero;
            return false;
        }
    }
}
