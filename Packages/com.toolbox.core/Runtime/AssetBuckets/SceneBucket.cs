#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>A list of scene paths taken from a folder, optionally kept in the Build Settings scene list.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Bucket/Scene Bucket", order = (int)MenuOrder.Bucket)]
    public class SceneBucket : GenericBucket<string>
    {
        public override string[] ItemNames => Items.Select(i => i.ReplaceRegex(@"^.*[/\\]([^/\\]+)\.unity$", "$1", RegexOptions.IgnoreCase)).ToArray();

#if UNITY_EDITOR
        [FormerlySerializedAs("m_MainPaths")] [SerializeField, HideInInspector] private string?[]? _mainPaths;
        [FormerlySerializedAs("m_MainScenes")] [SerializeField] private Object?[]? _mainScenes;
        [FormerlySerializedAs("m_SceneFolder")] [SerializeField] private Object? _sceneFolder;
        [FormerlySerializedAs("m_AutoUpdateBuildScenes")] [SerializeField] private bool _autoUpdateBuildScenes;

        public void OnValidate()
        {
            ValidateMainScenes();
            ValidateSceneList();
            UpdateBuildScenes(false);
        }

        private void UpdateBuildScenes(bool force)
        {
            if (!_autoUpdateBuildScenes && !force)
            {
                return;
            }

            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(Items.Select(path => new EditorBuildSettingsScene(path, true)));

            string?[] mainPaths = _mainPaths ?? new string?[0];
            for (int i = mainPaths.Length - 1; i >= 0; i--)
            {
                string? path = mainPaths[i];
                if (!string.IsNullOrEmpty(path))
                {
                    scenes.Insert(0, new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        public void ForceUpdateBuildScenes()
        {
            ValidateMainScenes();
            ValidateSceneList();
            UpdateBuildScenes(true);
        }

        private void ValidateMainScenes()
        {
            if (_mainScenes == null)
            {
                return;
            }

            _mainPaths = new string?[_mainScenes.Length];

            for (int i = 0; i < _mainScenes.Length; i++)
            {
                Object? scene = _mainScenes[i];
                string? path = scene ? AssetDatabase.GetAssetPath(scene) : null;
                bool isScene = !string.IsNullOrEmpty(path) && path!.EndsWith(".unity");
                _mainScenes[i] = isScene ? scene : null;
                _mainPaths[i] = isScene ? path : null;
            }
        }

        private void ValidateSceneList()
        {
            if (!_sceneFolder)
            {
                return;
            }

            string path = AssetDatabase.GetAssetPath(_sceneFolder);

            if (!Directory.Exists(path))
            {
                Debug.LogWarning($"{_sceneFolder} is not a folder.", this);
                _sceneFolder = null;
                return;
            }

            _items = Directory.GetFiles(path, "*.unity").Select(p => p.Replace("\\", "/")).ToArray();
        }

        public override bool Has(string itemName)
        {
            return Items.Any(item => item != null && (item.Equals(itemName, StringComparison.OrdinalIgnoreCase) || item.EndsWith($"/{itemName}.unity", StringComparison.OrdinalIgnoreCase)));
        }
#endif
    }
}
