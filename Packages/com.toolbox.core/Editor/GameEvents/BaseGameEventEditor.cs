#nullable enable
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for game events and variables: default fields, current value in Play mode, and a Raise button.</summary>
    [CustomEditor(typeof(BaseGameEvent), true), CanEditMultipleObjects]
    public class BaseGameEventEditor : UnityEditor.Editor
    {
        private VisualElement? _valueField;
        private Action? _updateValueField;
        private Button? _raiseButton;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            if (targets.Length == 1 && target is BaseGameVariable variable)
            {
                _valueField = CreateValueField(variable, out _updateValueField);
                root.Add(_valueField);
            }

            _raiseButton = new Button(RaiseAll) { text = "Raise" };
            root.Add(_raiseButton);

            Refresh();
            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                EditorApplication.playModeStateChanged += OnPlayModeChanged;
                foreach (UnityEngine.Object t in targets)
                {
                    ((BaseGameEvent)t).GenericEvent += Refresh;
                }
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                EditorApplication.playModeStateChanged -= OnPlayModeChanged;
                foreach (UnityEngine.Object t in targets)
                {
                    if (t != null)
                    {
                        ((BaseGameEvent)t).GenericEvent -= Refresh;
                    }
                }
            });
            return root;
        }

        private void OnPlayModeChanged(PlayModeStateChange change)
        {
            Refresh();
        }

        private void RaiseAll()
        {
            foreach (UnityEngine.Object t in targets)
            {
                ((BaseGameEvent)t).Raise();
            }
        }

        private void Refresh()
        {
            bool playing = Application.isPlaying;
            _raiseButton?.SetEnabled(playing);
            if (_valueField != null)
            {
                _valueField.style.display = playing ? DisplayStyle.Flex : DisplayStyle.None;
                _updateValueField?.Invoke();
            }
        }

        /// <summary>Editable field for the runtime value; edits go through the variable's setter so listeners are notified once.</summary>
        private static VisualElement CreateValueField(BaseGameVariable variable, out Action update)
        {
            Type type = variable.ValueType;
            const string label = "Current Value";
            if (type == typeof(int))
            {
                IntegerField f = new IntegerField(label);
                f.RegisterValueChangedCallback(e => variable.BoxedValue = e.newValue);
                update = () => f.SetValueWithoutNotify((int)variable.BoxedValue!);
                return f;
            }

            if (type == typeof(float))
            {
                FloatField f = new FloatField(label);
                f.RegisterValueChangedCallback(e => variable.BoxedValue = e.newValue);
                update = () => f.SetValueWithoutNotify((float)variable.BoxedValue!);
                return f;
            }

            if (type == typeof(bool))
            {
                Toggle f = new Toggle(label);
                f.RegisterValueChangedCallback(e => variable.BoxedValue = e.newValue);
                update = () => f.SetValueWithoutNotify((bool)variable.BoxedValue!);
                return f;
            }

            if (type == typeof(string))
            {
                TextField f = new TextField(label);
                f.RegisterValueChangedCallback(e => variable.BoxedValue = e.newValue);
                update = () => f.SetValueWithoutNotify((string?)variable.BoxedValue ?? "");
                return f;
            }

            ObjectField o = new ObjectField(label) { objectType = type, allowSceneObjects = true };
            o.RegisterValueChangedCallback(e => variable.BoxedValue = e.newValue);
            update = () => o.SetValueWithoutNotify((UnityEngine.Object?)variable.BoxedValue);
            return o;
        }
    }
}
