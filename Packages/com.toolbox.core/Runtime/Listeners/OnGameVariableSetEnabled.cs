#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Enables or disables a component to follow a bool variable. Listens from Awake to OnDestroy, because the
    /// component may be this one. Derived from CoreUtils OnGameVariableSetEnabled.
    /// </summary>
    public class OnGameVariableSetEnabled : MonoBehaviour
    {
        [FormerlySerializedAs("m_ToggleVariable")]
        [SerializeField, AutoFillAsset] private GameVariableBool? _toggleVariable;

        [FormerlySerializedAs("m_Component")]
        [SerializeField] private Behaviour? _component;

        [FormerlySerializedAs("m_Invert")]
        [SerializeField] private bool _invert;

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
            if (_component == null)
            {
                Debug.LogWarning("No component assigned to enable or disable.", this);
                return;
            }

            _component.enabled = _invert ? !value : value;
        }
    }
}
