#nullable enable
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>On Awake, loads a scene additively unless a scene with that name is already loaded.</summary>
    public class AdditiveSceneLoader : MonoBehaviour
    {
#if UNITY_EDITOR
        [SerializeField] private Object? _scene;
#endif
        [SerializeField, ReadOnly, FormerlySerializedAs("m_SceneName")] private string? _sceneName;

        /// <summary>Scene path (without "Assets/" and ".unity") or name that is loaded on Awake.</summary>
        internal string? SceneName
        {
            get => _sceneName;
            set => _sceneName = value;
        }

        /// <summary>The async load started by Awake, or null when nothing was loaded.</summary>
        public AsyncOperation? LoadOperation { get; private set; }

        protected void Awake()
        {
            if (_sceneName.IsNullOrEmpty())
            {
                return;
            }

            string shortName = _sceneName.Substring(_sceneName.LastIndexOf('/') + 1);
            if (!SceneManager.GetSceneByName(shortName).IsValid())
            {
                LoadOperation = SceneManager.LoadSceneAsync(_sceneName, LoadSceneMode.Additive);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_scene)
            {
                _sceneName = null;
                return;
            }

            string path = AssetDatabase.GetAssetPath(_scene);
            if (path.StartsWith("Assets/"))
            {
                path = path.Substring("Assets/".Length);
            }

            if (path.EndsWith(".unity"))
            {
                path = path.Substring(0, path.Length - ".unity".Length);
            }

            _sceneName = path;
        }
#endif
    }
}
