#nullable enable
using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Shows a game variable's value as text in a label, with an optional number format. Derived from CoreUtils ValueTextBinding.</summary>
    public class ValueTextBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_Variable")]
        [SerializeField, AutoFillAsset] private BaseGameVariable? _variable;

        [FormerlySerializedAs("m_Label")]
        [SerializeField, AutoFill] private TextMeshProUGUI? _label;

        [FormerlySerializedAs("m_OptionalStringFormat")]
        [SerializeField] private string _optionalStringFormat = "";

        public UnityEventString OnChanged = new UnityEventString();

        private void OnEnable()
        {
            if (_variable == null)
            {
                Debug.LogWarning("ValueTextBinding has no variable.", this);
                return;
            }

            _variable.GenericEvent += OnVariableChanged;
            OnVariableChanged();
        }

        private void OnDisable()
        {
            if (_variable != null)
            {
                _variable.GenericEvent -= OnVariableChanged;
            }
        }

        private void OnVariableChanged()
        {
            UpdateText();
            if (_variable != null)
            {
                OnChanged.Invoke(_variable.ValueString);
            }
        }

        private void OnValidate()
        {
            UpdateText();
        }

        private void UpdateText()
        {
            if (_label == null || _variable == null)
            {
                return;
            }

            _label.text = Format(_variable, _optionalStringFormat);
        }

        /// <summary>
        /// The variable's text. With a format, int and float variables use it (invariant culture, like the
        /// variables' own text); a bad format or another variable type falls back to the plain text.
        /// </summary>
        internal static string Format(BaseGameVariable variable, string? format)
        {
            if (!format.IsNullOrEmpty())
            {
                try
                {
                    switch (variable)
                    {
                        case GameVariableInt intVariable:
                            return intVariable.Value.ToString(format, CultureInfo.InvariantCulture);
                        case GameVariableFloat floatVariable:
                            return floatVariable.Value.ToString(format, CultureInfo.InvariantCulture);
                    }
                }
                catch (FormatException e)
                {
                    Debug.LogWarning($"Bad number format '{format}' for {variable.name}: {e.Message}", variable);
                }
            }

            return variable.ValueString;
        }
    }
}
