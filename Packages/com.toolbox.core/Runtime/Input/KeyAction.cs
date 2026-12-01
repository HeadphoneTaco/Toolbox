#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>One registered key binding: a key combination, when it fires, and what it does.</summary>
    public sealed class KeyAction
    {
        private readonly BindingKey[] _keys;
        private readonly Func<string> _nameFunc;

        public readonly string KeyLabel;

        public KeyAction(Func<string> nameFunc, BindingKey[] keys, KeyType type, Action action)
        {
            _nameFunc = nameFunc ?? throw new ArgumentNullException(nameof(nameFunc));
            if (keys == null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            _keys = (BindingKey[])keys.Clone();
            Type = type;
            Action = action ?? throw new ArgumentNullException(nameof(action));

            string[] labels = new string[_keys.Length];
            for (int i = 0; i < _keys.Length; i++)
            {
                labels[i] = _keys[i].Label;
            }

            KeyLabel = string.Join("-", labels);
            MainKey = GetMainKey(_keys);
        }

        public string Name => _nameFunc();

        public Action Action { get; }

        public KeyType Type { get; }

        public int Count => _keys.Length;

        /// <summary>The first key that is not a modifier (Shift, Ctrl, Alt, Meta), else the first key.</summary>
        public BindingKey MainKey { get; }

        private static BindingKey GetMainKey(BindingKey[] keys)
        {
            foreach (BindingKey key in keys)
            {
                if (!key.IsNone && !key.IsModifier)
                {
                    return key;
                }
            }

            return keys.Length > 0 ? keys[0] : BindingKey.None;
        }

        private bool Triggers(BindingKey key)
        {
            switch (Type)
            {
                case KeyType.Down: return key.WasPressedThisFrame();
                case KeyType.Up: return key.WasReleasedThisFrame();
                case KeyType.Hold: return key.IsHeld();
                default:
                    Debug.LogError($"Invalid type found: {Type}");
                    return false;
            }
        }

        /// <summary>True when one key just triggered (per <see cref="Type"/>) and all the others are held.</summary>
        public bool IsPressed()
        {
            int first = -1;
            for (int i = 0; i < _keys.Length; i++)
            {
                if (!_keys[i].IsNone && Triggers(_keys[i]))
                {
                    first = i;
                    break;
                }
            }

            if (first < 0)
            {
                return false;
            }

            for (int i = 0; i < _keys.Length; i++)
            {
                if (i != first && !_keys[i].IsNone && !_keys[i].IsHeld())
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Runs the action when the combination is pressed. A throwing action is logged and counts as not fired.</summary>
        public bool Try()
        {
            if (!IsPressed())
            {
                return false;
            }

            try
            {
                Action();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return false;
            }

            if (Type != KeyType.Hold)
            {
                Debug.Log($"{KeyLabel} {Type}: {Name}");
            }

            return true;
        }

        public override string ToString() => KeyLabel + ": " + Name;
    }
}
