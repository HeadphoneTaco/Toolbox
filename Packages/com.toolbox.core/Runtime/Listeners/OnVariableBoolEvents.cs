#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises OnTrue, OnFalse and OnVariableChanged as a bool variable changes (and once at start). Derived from CoreUtils OnVariableBoolEvents.</summary>
    public class OnVariableBoolEvents : MonoBehaviour
    {
        [FormerlySerializedAs("m_Bool")]
        [SerializeField] private GameVariableBool? _bool;

        public UnityEvent OnTrue = new UnityEvent();
        public UnityEvent OnFalse = new UnityEvent();
        public UnityEventBool OnVariableChanged = new UnityEventBool();

        private void Awake()
        {
            if (_bool == null)
            {
                Debug.LogWarning($"No bool assigned to {name}.", this);
                return;
            }

            OnBoolChanged(_bool.Value);
            _bool.Changed += OnBoolChanged;
        }

        private void OnDestroy()
        {
            if (_bool != null)
            {
                _bool.Changed -= OnBoolChanged;
            }
        }

        private void OnBoolChanged(bool value)
        {
            if (value)
            {
                OnTrue.Invoke();
            }
            else
            {
                OnFalse.Invoke();
            }

            OnVariableChanged.Invoke(value);
        }
    }
}
