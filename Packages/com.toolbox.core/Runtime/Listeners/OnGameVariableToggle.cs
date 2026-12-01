#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises OnTrue, OnFalse and OnChanged as a bool variable changes (and once at start). Derived from CoreUtils OnGameVariableToggle.</summary>
    public class OnGameVariableToggle : MonoBehaviour
    {
        [FormerlySerializedAs("m_ToggleVariable")]
        [SerializeField, AutoFillAsset] private GameVariableBool? _toggleVariable;

        public UnityEvent OnTrue = new UnityEvent();
        public UnityEvent OnFalse = new UnityEvent();
        public UnityEventBool OnChanged = new UnityEventBool();

        private void Awake()
        {
            if (_toggleVariable != null)
            {
                _toggleVariable.Changed += OnChange;
                OnChange(_toggleVariable.Value);
            }
        }

        private void OnDestroy()
        {
            if (_toggleVariable != null)
            {
                _toggleVariable.Changed -= OnChange;
            }
        }

        private void OnChange(bool value)
        {
            if (value)
            {
                OnTrue.Invoke();
            }
            else
            {
                OnFalse.Invoke();
            }

            OnChanged.Invoke(value);
        }
    }
}
