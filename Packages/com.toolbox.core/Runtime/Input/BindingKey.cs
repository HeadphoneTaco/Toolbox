#nullable enable
using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace Toolbox.Core
{
    /// <summary>
    /// One key or mouse button used in a key binding. Replaces CoreUtils' KeyCode: a <see cref="Key"/> or a
    /// <see cref="MouseButton"/> converts to it implicitly. The default value is "no key".
    /// </summary>
    public readonly struct BindingKey : IEquatable<BindingKey>, IComparable<BindingKey>
    {
        private enum Kind
        {
            None = 0,
            Key = 1,
            Mouse = 2
        }

        private readonly Kind _kind;
        private readonly int _value;

        private BindingKey(Kind kind, int value)
        {
            _kind = kind;
            _value = value;
        }

        public static BindingKey None => default;

        public bool IsNone => _kind == Kind.None;
        public bool IsMouse => _kind == Kind.Mouse;
        public Key Key => _kind == Kind.Key ? (Key)_value : Key.None;
        public MouseButton MouseButton => (MouseButton)_value;

        public static implicit operator BindingKey(Key key) => key == Key.None ? default : new BindingKey(Kind.Key, (int)key);

        public static implicit operator BindingKey(MouseButton button) => new BindingKey(Kind.Mouse, (int)button);

        /// <summary>True for Shift, Alt, Ctrl and the Windows/Command (Meta) keys, left or right.</summary>
        public bool IsModifier
        {
            get
            {
                if (_kind != Kind.Key)
                {
                    return false;
                }

                switch ((Key)_value)
                {
                    case Key.LeftShift:
                    case Key.RightShift:
                    case Key.LeftAlt:
                    case Key.RightAlt:
                    case Key.LeftCtrl:
                    case Key.RightCtrl:
                    case Key.LeftMeta:
                    case Key.RightMeta:
                        return true;
                    default:
                        return false;
                }
            }
        }

        /// <summary>The other side of a modifier, so the left and right key count as one, as in CoreUtils.</summary>
        private static Key Twin(Key key)
        {
            switch (key)
            {
                case Key.LeftShift: return Key.RightShift;
                case Key.RightShift: return Key.LeftShift;
                case Key.LeftCtrl: return Key.RightCtrl;
                case Key.RightCtrl: return Key.LeftCtrl;
                case Key.LeftAlt: return Key.RightAlt;
                case Key.RightAlt: return Key.LeftAlt;
                case Key.LeftMeta: return Key.RightMeta;
                case Key.RightMeta: return Key.LeftMeta;
                default: return Key.None;
            }
        }

        /// <summary>True while the key or button is held (either side of a modifier counts).</summary>
        public bool IsHeld() => Any(c => c.isPressed);

        /// <summary>True in the frame the key or button went down.</summary>
        public bool WasPressedThisFrame() => Any(c => c.wasPressedThisFrame);

        /// <summary>True in the frame the key or button came up.</summary>
        public bool WasReleasedThisFrame() => Any(c => c.wasReleasedThisFrame);

        private bool Any(Func<ButtonControl, bool> test)
        {
            switch (_kind)
            {
                case Kind.Key:
                {
                    Keyboard? keyboard = Keyboard.current;
                    if (keyboard == null)
                    {
                        return false;
                    }

                    Key key = (Key)_value;
                    Key twin = Twin(key);
                    return test(keyboard[key]) || (twin != Key.None && test(keyboard[twin]));
                }
                case Kind.Mouse:
                {
                    Mouse? mouse = Mouse.current;
                    ButtonControl? button = mouse == null ? null : Button(mouse, MouseButton);
                    return button != null && test(button);
                }
                default:
                    return false;
            }
        }

        private static ButtonControl? Button(Mouse mouse, MouseButton button)
        {
            switch (button)
            {
                case MouseButton.Left: return mouse.leftButton;
                case MouseButton.Right: return mouse.rightButton;
                case MouseButton.Middle: return mouse.middleButton;
                case MouseButton.Forward: return mouse.forwardButton;
                case MouseButton.Back: return mouse.backButton;
                default: return null;
            }
        }

        /// <summary>The short text used in the on-screen list and the log, such as "Ctrl", "Up", "5" or "LClick".</summary>
        public string Label
        {
            get
            {
                if (_kind == Kind.Mouse)
                {
                    switch (MouseButton)
                    {
                        case MouseButton.Left: return "LClick";
                        case MouseButton.Right: return "RClick";
                        case MouseButton.Middle: return "Middle Click";
                        case MouseButton.Forward: return "Forward Click";
                        case MouseButton.Back: return "Back Click";
                        default: return MouseButton.ToString();
                    }
                }

                if (_kind == Kind.None)
                {
                    return "None";
                }

                Key key = (Key)_value;
                switch (key)
                {
                    case Key.UpArrow: return "Up";
                    case Key.DownArrow: return "Down";
                    case Key.RightArrow: return "Right";
                    case Key.LeftArrow: return "Left";
                    case Key.PageUp: return "PgUp";
                    case Key.PageDown: return "PgDn";
                    case Key.Digit0: return "0";
                    case Key.Digit1: return "1";
                    case Key.Digit2: return "2";
                    case Key.Digit3: return "3";
                    case Key.Digit4: return "4";
                    case Key.Digit5: return "5";
                    case Key.Digit6: return "6";
                    case Key.Digit7: return "7";
                    case Key.Digit8: return "8";
                    case Key.Digit9: return "9";
                    case Key.Quote: return "'";
                    case Key.Comma: return ",";
                    case Key.Period: return ".";
                    case Key.Slash: return "/";
                    case Key.Semicolon: return ";";
                    case Key.Equals: return "=";
                    case Key.LeftBracket: return "[";
                    case Key.Backslash: return "\\";
                    case Key.RightBracket: return "]";
                    case Key.Backquote: return "`";
                    case Key.LeftShift:
                    case Key.RightShift: return "Shift";
                    case Key.LeftCtrl:
                    case Key.RightCtrl: return "Ctrl";
                    case Key.LeftAlt:
                    case Key.RightAlt: return "Alt";
                    case Key.LeftMeta:
                    case Key.RightMeta: return "Meta";
                    default: return key.ToString();
                }
            }
        }

        public bool Equals(BindingKey other) => _kind == other._kind && _value == other._value;

        public override bool Equals(object? obj) => obj is BindingKey other && Equals(other);

        public override int GetHashCode() => ((int)_kind * 397) ^ _value;

        /// <summary>Orders keys before mouse buttons, then by value, so the on-screen list is stable.</summary>
        public int CompareTo(BindingKey other)
        {
            int byKind = _kind.CompareTo(other._kind);
            return byKind != 0 ? byKind : _value.CompareTo(other._value);
        }

        public override string ToString() => Label;
    }
}
