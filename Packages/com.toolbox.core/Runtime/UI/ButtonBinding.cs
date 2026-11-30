#nullable enable
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Toolbox.Core
{
    /// <summary>Raises a game event when a button is clicked, and optionally labels the button with the event's name. Derived from CoreUtils ButtonBinding.</summary>
    public class ButtonBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_GameEvent")]
        [SerializeField, AutoFillAsset(CanBeNull = true)] private BaseGameEvent? _gameEvent;

        [FormerlySerializedAs("m_Button")]
        [SerializeField, AutoFill] private Button? _button;

        [FormerlySerializedAs("m_Label")]
        [SerializeField, AutoFillFromChildren] private TextMeshProUGUI? _label;

        [FormerlySerializedAs("m_OverrideName")]
        [FormerlySerializedAs("OverrideName")]
        [SerializeField] private bool _overrideName;

        public object? Data { get; set; }

        /// <summary>The label text; empty when there is no label.</summary>
        public string Text
        {
            get => _label != null ? _label.text : "";
            set
            {
                if (_label != null)
                {
                    _label.text = value;
                }
            }
        }

        public event Action<ButtonBinding>? Clicked;

        private void OnEnable()
        {
            if (_button == null)
            {
                Debug.LogWarning("ButtonBinding has no Button.", this);
                return;
            }

            _button.onClick.AddListener(OnClick);
            ApplyName();
        }

        private void OnDisable()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(OnClick);
            }
        }

        private void OnClick()
        {
            if (_gameEvent != null)
            {
                _gameEvent.Raise();
            }

            Clicked?.Invoke(this);
        }

        private void Reset()
        {
            _button = GetComponentInChildren<Button>();
            _label = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void OnValidate()
        {
            ApplyName();
        }

        private void ApplyName()
        {
            if (_label != null && _gameEvent != null && !_overrideName)
            {
                _label.text = _gameEvent.Name;
            }
        }
    }
}
