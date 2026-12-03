#nullable enable
using System.IO;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Saves the chosen game variables to a JSON file under <see cref="Application.persistentDataPath"/> and reloads
    /// them on Start. A change marks the data dirty and the file is written on the next Update. Derived from CoreUtils Storage.
    /// </summary>
    public class Storage : MonoBehaviour
    {
        [SerializeField] private string _fileName = "Saves/Game01";
        [SerializeField] private BaseGameVariable[] _savedVariables = System.Array.Empty<BaseGameVariable>();
        [SerializeField, Tooltip("Log a line each time the file is saved or loaded.")] private bool _logSaves;

        private bool _dirty;
        private bool _subscribed;

        /// <summary>The full path of the save file, or null when the file name is empty or unsafe.</summary>
        public string? FilePath => VariableStorageFile.GetPath(_fileName);

        private void Start()
        {
            Load();
            Subscribe();
        }

        private void Update()
        {
            if (_dirty)
            {
                _dirty = false;
                Save();
            }
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        public void Load()
        {
            string? path = FilePath;
            if (path == null)
            {
                Debug.LogError($"Storage: '{_fileName}' is not a usable file name. Use a relative name such as Saves/Game01.", this);
                return;
            }

            if (!File.Exists(path))
            {
                return;
            }

            if (VariableStorageFile.Apply(File.ReadAllText(path), _savedVariables, this) && _logSaves)
            {
                Debug.Log($"Storage: loaded {path}", this);
            }
        }

        public void Save()
        {
            if (_savedVariables == null || _savedVariables.Length == 0)
            {
                Debug.LogWarning("Storage: no variables found. Save skipped.", this);
                return;
            }

            string? path = FilePath;
            if (path == null)
            {
                Debug.LogError($"Storage: '{_fileName}' is not a usable file name. Save skipped.", this);
                return;
            }

            FileUtils.WriteAllText(path, VariableStorageFile.ToJson(_savedVariables, this));
            if (_logSaves)
            {
                Debug.Log($"Storage: saved {path}", this);
            }
        }

        private void Subscribe()
        {
            if (_subscribed)
            {
                return;
            }

            _subscribed = true;
            foreach (BaseGameVariable variable in _savedVariables)
            {
                if (variable != null)
                {
                    variable.GenericEvent += OnVariableChanged;
                }
            }
        }

        private void Unsubscribe()
        {
            if (!_subscribed)
            {
                return;
            }

            _subscribed = false;
            foreach (BaseGameVariable variable in _savedVariables)
            {
                if (variable != null)
                {
                    variable.GenericEvent -= OnVariableChanged;
                }
            }
        }

        private void OnVariableChanged()
        {
            _dirty = true;
        }
    }
}
