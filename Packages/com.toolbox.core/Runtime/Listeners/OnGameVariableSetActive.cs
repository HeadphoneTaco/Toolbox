#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Shows or hides a target object (this one by default) to follow a bool variable. Listens from Awake to OnDestroy,
    /// because a hidden target may be this object. Derived from CoreUtils OnGameVariableSetActive.
    /// </summary>
    public class OnGameVariableSetActive : MonoBehaviour
    {
        [FormerlySerializedAs("m_ToggleVariable")]
        [SerializeField, AutoFillAsset] private GameVariableBool? _toggleVariable;

        [FormerlySerializedAs("m_Target")]
        [SerializeField, AutoFill] private GameObject? _target;

        private void Awake()
        {
            if (_target == null)
            {
                _target = gameObject;
            }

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
            if (_target != null)
            {
                _target.SetActive(value);
            }
        }
    }
}
