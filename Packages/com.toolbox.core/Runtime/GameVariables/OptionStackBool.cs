#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// A bool variable that several objects push values onto. The latest live entry wins; with no entries
    /// the value falls back to the initial value. Entries of destroyed controllers are dropped.
    /// Derived from CoreUtils OptionStackBool.
    /// </summary>
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Option Stack Bool", order = (int)MenuOrder.VariableBool)]
    public class OptionStackBool : GameVariableBool
    {
        private readonly List<KeyValuePair<Object, bool>> _pairs = new List<KeyValuePair<Object, bool>>();
        private bool _allowDirectSet;

        /// <summary>Number of live entries on the stack (destroyed controllers are not counted).</summary>
        public int OptionCount
        {
            get
            {
                PruneDestroyed();
                return _pairs.Count;
            }
        }

        /// <summary>Direct writes are refused: the value is owned by the stack. The current value is kept and nothing is raised.</summary>
        protected override bool Sanitize(bool value)
        {
            if (_allowDirectSet)
            {
                return value;
            }

            Debug.LogError($"{name}: an Option Stack value cannot be set directly (use AddOption/RemoveOption). The value is unchanged.", this);
            return GetValue();
        }

        /// <summary>Restores the initial value and empties the stack, without raising anything.</summary>
        public override void ResetValue()
        {
            _pairs.Clear();
            _allowDirectSet = true;
            try
            {
                base.ResetValue();
            }
            finally
            {
                _allowDirectSet = false;
            }
        }

        /// <summary>Pushes (or replaces) the controller's entry as the newest one. Returns the resulting value.</summary>
        public bool AddOption(Object controller, bool value)
        {
            if (controller == null)
            {
                Debug.LogError($"{name}: AddOption needs a live controller object; got null or a destroyed object. Ignored.", this);
                return GetValue();
            }

            int existing = IndexOf(controller);
            if (existing >= 0)
            {
                Debug.LogWarning($"Existing pair for {controller.name} found. Resetting value to {value}.", this);
                _pairs.RemoveAt(existing);
            }

            _pairs.Add(new KeyValuePair<Object, bool>(controller, value));
            UpdateValue();
            return GetValue();
        }

        /// <summary>Removes the controller's entry. Returns the resulting value.</summary>
        public bool RemoveOption(Object controller)
        {
            if (controller == null)
            {
                Debug.LogWarning($"{name}: RemoveOption got null or a destroyed object. Nothing to remove; destroyed controllers are pruned.", this);
                UpdateValue();
                return GetValue();
            }

            int existing = IndexOf(controller);
            if (existing >= 0)
            {
                _pairs.RemoveAt(existing);
            }
            else
            {
                Debug.LogWarning($"Stack option not found. Can't remove {controller.name} from pair list.", this);
            }

            UpdateValue();
            return GetValue();
        }

        private int IndexOf(Object controller)
        {
            for (int i = 0; i < _pairs.Count; i++)
            {
                // Reference comparison: Unity's == treats any two destroyed objects as equal.
                if (ReferenceEquals(_pairs[i].Key, controller))
                {
                    return i;
                }
            }

            return -1;
        }

        private void PruneDestroyed()
        {
            for (int i = _pairs.Count - 1; i >= 0; i--)
            {
                if (_pairs[i].Key == null)
                {
                    _pairs.RemoveAt(i);
                }
            }
        }

        private void UpdateValue()
        {
            PruneDestroyed();
            bool newValue = _pairs.Count > 0 ? _pairs[_pairs.Count - 1].Value : _initialValue;
            if (newValue == GetValue())
            {
                return;
            }

            _currentValue = newValue;
            Raise();
        }
    }
}
