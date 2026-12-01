#nullable enable
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Raises a game event when the named input action is released (CoreUtils used an Input Manager button).
    /// The action is found by name in the project-wide actions (Project Settings > Input System Package), or in
    /// <c>Actions</c> when an asset is assigned. Reads the new Input System.
    /// </summary>
    public class RaiseGameEventOnInput : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("m_Event")] private GameEvent? _event;
        [SerializeField, FormerlySerializedAs("m_InputName")] private string _inputName = "Menu";
        [SerializeField] private InputActionAsset? _actions;

        private InputAction? _action;
        private bool _enabledByUs;
        private bool _warnedMissing;

        /// <summary>The action asset searched by name. When null the project-wide actions are used.</summary>
        public InputActionAsset? Actions
        {
            get => _actions;
            set => _actions = value;
        }

        private void OnEnable()
        {
            _warnedMissing = false;
            _action = Find();
            if (_action != null && !_action.enabled)
            {
                // An asset assigned here is not enabled by anyone else; the project-wide actions already are.
                _action.Enable();
                _enabledByUs = true;
            }
        }

        private void OnDisable()
        {
            if (_action != null && _enabledByUs)
            {
                _action.Disable();
            }

            _enabledByUs = false;
            _action = null;
        }

        private InputAction? Find()
        {
            InputActionAsset? asset = _actions != null ? _actions : InputSystem.actions;
            return asset == null ? null : asset.FindAction(_inputName, false);
        }

        private void Update()
        {
            if (_action == null)
            {
                _action = Find();
                if (_action == null)
                {
                    if (!_warnedMissing)
                    {
                        _warnedMissing = true;
                        Debug.LogWarning($"{nameof(RaiseGameEventOnInput)} on '{name}' found no input action named '{_inputName}'.", this);
                    }

                    return;
                }
            }

            if (!_action.WasReleasedThisFrame())
            {
                return;
            }

            if (_event == null)
            {
                Debug.LogWarning($"{nameof(RaiseGameEventOnInput)} on '{name}' has no event assigned.", this);
                return;
            }

            _event.Raise();
        }
    }
}
