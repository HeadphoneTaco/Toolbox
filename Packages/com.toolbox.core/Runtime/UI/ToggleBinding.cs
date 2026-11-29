#nullable enable
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Toolbox.Core
{
    /// <summary>Keeps a toggle and a bool game variable in step, both ways. Derived from CoreUtils ToggleBinding.</summary>
    public class ToggleBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_Variable")]
        [SerializeField, AutoFillAsset] private GameVariableBool? _variable;

        [FormerlySerializedAs("m_Control")]
        [SerializeField, AutoFillFromChildren] private Toggle? _control;

        [FormerlySerializedAs("m_Label")]
        [SerializeField, AutoFillFromChildren] private TextMeshProUGUI? _label;

        private void OnEnable()
        {
            if (_variable == null || _control == null)
            {
                Debug.LogWarning("ToggleBinding needs a variable and a Toggle.", this);
                return;
            }

            _control.SetIsOnWithoutNotify(_variable.Value);
            _variable.Changed += OnVariableChanged;
            _control.onValueChanged.AddListener(OnControlChanged);
            ApplyName();
        }

        private void OnDisable()
        {
            if (_variable != null)
            {
                _variable.Changed -= OnVariableChanged;
            }

            if (_control != null)
            {
                _control.onValueChanged.RemoveListener(OnControlChanged);
            }
        }

        private void OnVariableChanged(bool value)
        {
            if (_control != null)
            {
                _control.SetIsOnWithoutNotify(value);
            }
        }

        private void OnControlChanged(bool value)
        {
            if (_variable != null)
            {
                _variable.Value = value;
            }
        }

        private void OnValidate()
        {
            ApplyName();
        }

        private void ApplyName()
        {
            if (_label != null && _variable != null)
            {
                _label.text = _variable.Name;
            }
        }
    }
}
