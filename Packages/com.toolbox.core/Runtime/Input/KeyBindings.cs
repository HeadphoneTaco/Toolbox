#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Key-binding service: register a key (or combination) with a name and an action, and it fires on press, release or
    /// while held. Shows the list of bindings on screen. Derived from CoreUtils' <c>Keyboard</c>; renamed because that
    /// clashes with the Input System's <c>Keyboard</c>, and rebuilt on Input System keys and mouse buttons.
    /// Pass a <see cref="UnityEngine.InputSystem.Key"/>, a <see cref="UnityEngine.InputSystem.LowLevel.MouseButton"/> or a
    /// <c>BindingKey[]</c> combination such as <c>new BindingKey[] { Key.LeftCtrl, Key.S }</c>.
    /// Bindings only exist while playing: registering outside play mode returns null.
    /// </summary>
    public class KeyBindings : Singleton<KeyBindings>
    {
        private readonly List<KeyAction> _actions = new List<KeyAction>();
        private List<KeyAction>? _keyGroups;
        private string _guiText = "";

        // OnKeyDown
        public static KeyAction? OnKeyDown(string name, BindingKey key, Action action) => OnKey(() => name, key, KeyType.Down, action);

        public static KeyAction? OnKeyDown(string name, BindingKey[] keys, Action action) => OnKey(() => name, keys, KeyType.Down, action);

        public static KeyAction? OnKeyDown(Func<string> nameFunc, BindingKey key, Action action) => OnKey(nameFunc, key, KeyType.Down, action);

        public static KeyAction? OnKeyDown(Func<string> nameFunc, BindingKey[] keys, Action action) => OnKey(nameFunc, keys, KeyType.Down, action);

        // OnKeyUp
        public static KeyAction? OnKeyUp(string name, BindingKey key, Action action) => OnKey(() => name, key, KeyType.Up, action);

        public static KeyAction? OnKeyUp(string name, BindingKey[] keys, Action action) => OnKey(() => name, keys, KeyType.Up, action);

        public static KeyAction? OnKeyUp(Func<string> nameFunc, BindingKey key, Action action) => OnKey(nameFunc, key, KeyType.Up, action);

        public static KeyAction? OnKeyUp(Func<string> nameFunc, BindingKey[] keys, Action action) => OnKey(nameFunc, keys, KeyType.Up, action);

        // OnKeyHold
        public static KeyAction? OnKeyHold(string name, BindingKey key, Action action) => OnKey(() => name, key, KeyType.Hold, action);

        public static KeyAction? OnKeyHold(string name, BindingKey[] keys, Action action) => OnKey(() => name, keys, KeyType.Hold, action);

        public static KeyAction? OnKeyHold(Func<string> nameFunc, BindingKey key, Action action) => OnKey(nameFunc, key, KeyType.Hold, action);

        public static KeyAction? OnKeyHold(Func<string> nameFunc, BindingKey[] keys, Action action) => OnKey(nameFunc, keys, KeyType.Hold, action);

        private static KeyAction? OnKey(Func<string> nameFunc, BindingKey key, KeyType type, Action action)
        {
            return OnKey(nameFunc, new[] { key }, type, action);
        }

        private static KeyAction? OnKey(Func<string> nameFunc, BindingKey[] keys, KeyType type, Action action)
        {
            if (keys == null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            bool allNone = true;
            foreach (BindingKey key in keys)
            {
                allNone &= key.IsNone;
            }

            if (allNone)
            {
                return null;
            }

            KeyBindings? instance = Instance;
            if (instance == null)
            {
                // Not playing (or quitting): there is no service to hold the binding.
                return null;
            }

            KeyAction keyAction = new KeyAction(nameFunc, keys, type, action);
            instance._actions.Add(keyAction);
            instance.UpdateKeys();
            return keyAction;
        }

        public static bool HasAction(KeyAction action)
        {
            return Exists && Instance != null && Instance._actions.Contains(action);
        }

        /// <summary>The text shown on screen: one line per distinct binding, ordered by main key.</summary>
        internal string GuiText => _guiText;

        private void UpdateKeys()
        {
            // OrderBy is stable, so bindings with equal keys keep the order they were registered in.
            _guiText = string.Join("\n", _actions.OrderBy(a => a.MainKey).Select(a => a.ToString()).Distinct());
            _keyGroups = _actions.OrderByDescending(a => a.Count).ThenByDescending(a => a.MainKey).ToList();
        }

        private void Update()
        {
            if (_keyGroups == null)
            {
                UpdateKeys();
            }

            if (_keyGroups == null)
            {
                return;
            }

            string? foundKeyLabel = null;
            for (int i = 0; i < _keyGroups.Count; i++)
            {
                if (!string.IsNullOrEmpty(foundKeyLabel) && _keyGroups[i].KeyLabel != foundKeyLabel)
                {
                    return;
                }

                if (_keyGroups[i].Try())
                {
                    foundKeyLabel = _keyGroups[i].KeyLabel;
                    UpdateKeys();
                }
            }
        }

        private void OnGUI()
        {
            if (string.IsNullOrEmpty(_guiText))
            {
                return;
            }

            GUIContent content = new GUIContent(_guiText);
            Vector2 size = GUI.skin.textField.CalcSize(content);
            GUI.enabled = false;
            GUI.TextField(new Rect(10, Screen.height - size.y - 10, size.x, size.y), _guiText);
            GUI.enabled = true;
        }
    }
}
