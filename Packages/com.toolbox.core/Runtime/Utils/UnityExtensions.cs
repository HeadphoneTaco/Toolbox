#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Extension methods for transforms, game objects, animators and audio clips.</summary>
    public static class UnityExtensions
    {
        /// <summary>Destroys all the children of the behaviour's game object.</summary>
        public static void DestroyAllChildren(this MonoBehaviour? obj)
        {
            if (obj)
            {
                obj!.transform.DestroyAllChildren();
            }
        }

        /// <summary>Destroys all the children of a transform.</summary>
        public static void DestroyAllChildren(this Transform? transform)
        {
            if (!transform)
            {
                return;
            }

            for (int i = transform!.childCount - 1; i >= 0; i--)
            {
                Transform t = transform.GetChild(i);
                if (!t)
                {
                    continue;
                }

                UnityUtils.DestroyObject(t);
            }
        }

        /// <summary>Returns an existing component of the given type, or adds and returns a new one.</summary>
        public static T GetOrAddComponent<T>(this Component component) where T : Component
        {
            return component.gameObject.GetOrAddComponent<T>();
        }

        /// <summary>Returns a component of the given type, adding it first when it is missing.</summary>
        public static T GetOrAddComponent<T>(this GameObject go) where T : Component
        {
            T result = go.GetComponent<T>();
            return result ? result : go.AddComponent<T>();
        }

        /// <summary>Finds the named direct child of a game object, or creates it (with an identity local transform).</summary>
        public static GameObject GetOrAddChildGameObject(this GameObject go, string name)
        {
            Transform childTransform = go.transform.Find(name);
            if (childTransform != null)
            {
                return childTransform.gameObject;
            }

            GameObject child = new GameObject(name);
            childTransform = child.transform;
            childTransform.parent = go.transform;
            childTransform.localPosition = Vector3.zero;
            childTransform.localRotation = Quaternion.identity;
            childTransform.localScale = Vector3.one;
            return child;
        }

        /// <summary>Returns a new list holding the direct children of the transform.</summary>
        public static List<Transform> GetChildren(this Transform t)
        {
            List<Transform> children = new List<Transform>();
            for (int i = 0; i < t.childCount; i++)
            {
                children.Add(t.GetChild(i));
            }

            return children;
        }

        /// <summary>The slash separated hierarchy path of the transform.</summary>
        public static string GetPath(this Transform current)
        {
            return current.parent == null ? current.name : $"{current.parent.GetPath()}/{current.name}";
        }

        public static void ResetTransform(this Transform? t)
        {
            if (t == null)
            {
                return;
            }

            t.localScale = Vector3.one;
            t.localRotation = Quaternion.identity;
            t.localPosition = Vector3.zero;
        }

        public static bool IsReset(this Transform? t)
        {
            if (!t)
            {
                return false;
            }

            return t!.localPosition.Approximately(Vector3.zero) && t.localScale.Approximately(Vector3.one) && t.localRotation.Approximately(Quaternion.identity);
        }

        /// <summary>Parents the transform to <paramref name="parent"/> with an identity local position and rotation.</summary>
        public static void SetParentRoot(this Transform? t, Transform parent)
        {
            if (!t)
            {
                return;
            }

            // CoreUtils passed 't' as its own parent here, which is rejected by Unity; the parameter is what was meant.
            t!.SetParent(parent, false);
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
        }

        public static void Pause(this Animator a)
        {
            a.speed = 0.000001f;
        }

        public static void Resume(this Animator a, float speed = 1)
        {
            a.speed = speed;
        }

        /// <summary>Plays the clip once on a shared, persistent audio source.</summary>
        public static void PlayOneShot(this AudioClip clip, float volume = 1)
        {
            DefaultAudioSource.PlayOneShot(clip, volume);
        }

        public static void StopOneShot(this AudioClip clip)
        {
            if (_defaultAudioSource && _defaultAudioSource.clip == clip)
            {
                _defaultAudioSource.Stop();
            }
        }

        private static AudioSource _defaultAudioSource = null!;

        private static AudioSource DefaultAudioSource => UnityUtils.GetOrSet(ref _defaultAudioSource, CreateDefaultAudioSource);

        private static AudioSource CreateDefaultAudioSource()
        {
            GameObject go = new GameObject("Default Audio Source");
            Object.DontDestroyOnLoad(go);
            return go.AddComponent<AudioSource>();
        }
    }
}
