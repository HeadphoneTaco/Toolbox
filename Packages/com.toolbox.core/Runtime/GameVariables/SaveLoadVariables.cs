#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Saves each variable of a bucket to PlayerPrefs when it changes and loads them on Awake. An optional game event
    /// resets progress. Derived from CoreUtils SaveLoadVariables.
    /// </summary>
    [DefaultExecutionOrder(-1500)]
    public class SaveLoadVariables : Singleton<SaveLoadVariables>
    {
        /// <summary>Every PlayerPrefs key this component writes starts with this, so reset never touches other keys.</summary>
        internal const string KeyPrefix = "Toolbox.GameVariable.";

        [SerializeField, AutoFillAsset] private GameVariableBucket? _gameVariablesToSave;
        [SerializeField, AutoFillAsset(CanBeNull = true)] private GameEvent? _resetProgressEvent;
        [SerializeField, Tooltip("Log a line for each variable saved or loaded.")] private bool _logSaves;

        private readonly Dictionary<BaseGameVariable, Action> _handlers = new Dictionary<BaseGameVariable, Action>();
        private bool _resetting;

        internal static string KeyFor(BaseGameVariable variable) => KeyPrefix + variable.name;

        public void Awake()
        {
            if (_resetProgressEvent != null)
            {
                _resetProgressEvent.GenericEvent += OnResetProgress;
            }

            LoadAllInstance();
            SubscribeAllInstance();
        }

        public void OnDestroy()
        {
            if (_resetProgressEvent != null)
            {
                _resetProgressEvent.GenericEvent -= OnResetProgress;
            }

            UnsubscribeAllInstance();
        }

        public static void LoadAll()
        {
            if (Exists)
            {
                Instance.LoadAllInstance();
            }
        }

        public static void SubscribeAll()
        {
            if (Exists)
            {
                Instance.SubscribeAllInstance();
            }
        }

        private void OnResetProgress()
        {
            _resetting = true;
            try
            {
                foreach (BaseGameVariable variable in UniqueVariables(report: true))
                {
                    PlayerPrefs.DeleteKey(KeyFor(variable));
                    variable.ResetValue();
                    variable.Raise();
                }

                PlayerPrefs.Save();
            }
            finally
            {
                _resetting = false;
            }
        }

        private void LoadAllInstance()
        {
            foreach (BaseGameVariable variable in UniqueVariables(report: true))
            {
                string value = PlayerPrefs.GetString(KeyFor(variable));
                if (value.IsNullOrEmpty())
                {
                    continue;
                }

                if (_logSaves)
                {
                    Debug.Log($"Loading {variable.name} to {value}", variable);
                }

                VariableStorageFile.TrySetFromText(variable, value, variable);
            }
        }

        private void SubscribeAllInstance()
        {
            foreach (BaseGameVariable variable in UniqueVariables())
            {
                if (_handlers.ContainsKey(variable))
                {
                    continue;
                }

                BaseGameVariable captured = variable;
                Action handler = () => Save(captured);
                _handlers.Add(variable, handler);
                variable.GenericEvent += handler;
            }
        }

        private void UnsubscribeAllInstance()
        {
            foreach (KeyValuePair<BaseGameVariable, Action> pair in _handlers)
            {
                if (pair.Key != null)
                {
                    pair.Key.GenericEvent -= pair.Value;
                }
            }

            _handlers.Clear();
        }

        private void Save(BaseGameVariable variable)
        {
            if (_resetting)
            {
                return;
            }

            if (_logSaves)
            {
                Debug.Log($"Saving {variable.name} to '{variable.ValueString}'", variable);
            }

            PlayerPrefs.SetString(KeyFor(variable), variable.ValueString);
            PlayerPrefs.Save();
        }

        /// <summary>The bucket's non-null variables whose asset names are unique. Duplicates are logged and skipped.</summary>
        private List<BaseGameVariable> UniqueVariables(bool report = false)
        {
            List<BaseGameVariable> result = new List<BaseGameVariable>();
            if (_gameVariablesToSave == null)
            {
                Debug.LogWarning("SaveLoadVariables: no Game Variable Bucket is assigned, so nothing is saved.", this);
                return result;
            }

            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.Ordinal);
            BaseGameVariable[] items = _gameVariablesToSave.Items;
            foreach (BaseGameVariable item in items)
            {
                if (item != null)
                {
                    counts[item.name] = counts.TryGetValue(item.name, out int n) ? n + 1 : 1;
                }
            }

            HashSet<string> reported = new HashSet<string>(StringComparer.Ordinal);
            foreach (BaseGameVariable item in items)
            {
                if (item == null)
                {
                    continue;
                }

                if (counts[item.name] > 1)
                {
                    if (report && reported.Add(item.name))
                    {
                        Debug.LogError($"SaveLoadVariables: more than one variable in the bucket is named '{item.name}', so none of them is saved. Give each a unique name.", item);
                    }

                    continue;
                }

                result.Add(item);
            }

            return result;
        }
    }
}
