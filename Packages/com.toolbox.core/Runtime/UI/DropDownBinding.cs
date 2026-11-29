#nullable enable
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Keeps a dropdown and a game variable in step by matching the option text to the variable's text. Derived from CoreUtils DropDownBinding.</summary>
    public class DropDownBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_Variable")]
        [SerializeField, AutoFillAsset] private BaseGameVariable? _variable;

        [FormerlySerializedAs("m_Dropdown")]
        [SerializeField, AutoFill] private TMP_Dropdown? _dropdown;

        public UnityEventString OnChanged = new UnityEventString();

        private void OnEnable()
        {
            if (_variable == null || _dropdown == null)
            {
                Debug.LogWarning("DropDownBinding needs a variable and a dropdown.", this);
                return;
            }

            _variable.GenericEvent += OnVariableChanged;
            _dropdown.onValueChanged.AddListener(OnDropdownChanged);
            OnVariableChanged();
        }

        private void OnDisable()
        {
            if (_variable != null)
            {
                _variable.GenericEvent -= OnVariableChanged;
            }

            if (_dropdown != null)
            {
                _dropdown.onValueChanged.RemoveListener(OnDropdownChanged);
            }
        }

        private void OnDropdownChanged(int optionIndex)
        {
            if (_variable == null || _dropdown == null)
            {
                return;
            }

            string text = _dropdown.options[optionIndex].text;
            try
            {
                _variable.ValueString = text;
            }
            catch (Exception e) when (e is FormatException || e is NotSupportedException)
            {
                Debug.LogWarning($"Couldn't set {_variable.name} from option '{text}': {e.Message}", this);
                UpdateDropdown();
            }
        }

        private void OnVariableChanged()
        {
            UpdateDropdown();
            if (_variable != null)
            {
                OnChanged.Invoke(_variable.ValueString);
            }
        }

        private void OnValidate()
        {
            UpdateDropdown();
        }

        private void UpdateDropdown()
        {
            if (_dropdown == null || _variable == null)
            {
                return;
            }

            // Nothing to select yet (for example a variable in edit mode before Play sets its value). A null value
            // reads as "--null--" in ValueString, so check the value itself.
            string current = _variable.ValueString;
            if (_variable.BoxedValue == null || string.IsNullOrEmpty(current))
            {
                return;
            }

            int index = _dropdown.options.IndexOf(o => o.text.Equals(current, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                _dropdown.SetValueWithoutNotify(index);
            }
            else
            {
                Debug.LogWarning($"Couldn't select dropdown value {current} because it's not in the dropdown values.", this);
            }
        }
    }
}
