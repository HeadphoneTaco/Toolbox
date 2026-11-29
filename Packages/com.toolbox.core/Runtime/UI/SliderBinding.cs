#nullable enable
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Toolbox.Core
{
    /// <summary>Keeps a slider and a float-range game variable in step, both ways. The slider's position is the variable's Progress (0 to 1). Derived from CoreUtils SliderBinding.</summary>
    public class SliderBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_Variable")]
        [SerializeField, AutoFillAsset] private GameVariableFloatRange? _variable;

        [FormerlySerializedAs("m_Control")]
        [SerializeField, AutoFill] private Slider? _control;

        [FormerlySerializedAs("m_Label")]
        [SerializeField, AutoFillFromChildren] private TextMeshProUGUI? _label;

        private void OnEnable()
        {
            if (_variable == null || _control == null)
            {
                Debug.LogWarning("SliderBinding needs a variable and a Slider.", this);
                return;
            }

            ShowProgress();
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

        private void ShowProgress()
        {
            if (_variable != null && _control != null)
            {
                _control.SetValueWithoutNotify(Mathf.Lerp(_control.minValue, _control.maxValue, _variable.Progress));
            }
        }

        private void OnVariableChanged(float value)
        {
            ShowProgress();
        }

        private void OnControlChanged(float value)
        {
            if (_variable != null && _control != null)
            {
                _variable.Progress = _control.normalizedValue;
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
