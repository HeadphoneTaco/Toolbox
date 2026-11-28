#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Small window that asks for the name of a new item for the searchable pop-up's "Create new..." entry.</summary>
    internal sealed class CreateItemPrompt : EditorWindow
    {
        private List<string> _existing = new List<string>();
        private Action<string>? _onCreate;
        private TextField? _field;
        private Label? _problem;
        private Button? _create;

        public static void Show(IEnumerable<string> existingPaths, Action<string> onCreate)
        {
            CreateItemPrompt window = CreateInstance<CreateItemPrompt>();
            window._existing = new List<string>(existingPaths);
            window._onCreate = onCreate;
            window.titleContent = new GUIContent("Create new item");
            window.minSize = new Vector2(260f, 90f);
            window.maxSize = new Vector2(420f, 90f);
            window.ShowUtility();
            window.Build();
        }

        private void Build()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            root.style.paddingLeft = 8;
            root.style.paddingRight = 8;
            root.style.paddingTop = 8;

            _field = new TextField("Name");
            _field.RegisterValueChangedCallback(_ => Refresh());
            _field.RegisterCallback<KeyDownEvent>(OnKeyDown);
            root.Add(_field);

            _problem = new Label();
            root.Add(_problem);

            _create = new Button(Accept) { text = "Create" };
            root.Add(_create);

            Refresh();
            _field.Focus();
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
            {
                Accept();
            }
            else if (evt.keyCode == KeyCode.Escape)
            {
                Close();
            }
        }

        private void Refresh()
        {
            string? name = CreateItemRules.Validate(_field?.value, _existing, out string problem);
            if (_problem != null)
            {
                _problem.text = _field != null && _field.value.Length == 0 ? string.Empty : problem;
            }

            _create?.SetEnabled(name != null);
        }

        private void Accept()
        {
            string? name = CreateItemRules.Validate(_field?.value, _existing, out _);
            if (name == null)
            {
                return;
            }

            Action<string>? callback = _onCreate;
            Close();
            callback?.Invoke(name);
        }
    }
}
