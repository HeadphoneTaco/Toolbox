#nullable enable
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
        private TextField? _valueField;
        private Button? _raiseButton;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            _valueField = new TextField("Current Value") { isReadOnly = true };
            _raiseButton = new Button(RaiseAll) { text = "Raise" };
            root.Add(_valueField);
            root.Add(_raiseButton);

            Refresh();
            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                EditorApplication.playModeStateChanged += OnPlayModeChanged;
                foreach (Object t in targets)
                {
                    ((BaseGameEvent)t).GenericEvent += Refresh;
                }
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                EditorApplication.playModeStateChanged -= OnPlayModeChanged;
                foreach (Object t in targets)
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
            foreach (Object t in targets)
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
                bool show = playing && targets.Length == 1 && target is BaseGameVariable;
                _valueField.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                if (show)
                {
                    _valueField.SetValueWithoutNotify(((BaseGameEvent)target).ValueString);
                }
            }
        }
    }
}
