#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// A reorderable list with named columns, for IMGUI inspectors. Call <see cref="OnGUI"/> from
    /// <c>OnInspectorGUI</c>. It is IMGUI because <see cref="ReorderableList"/> is.
    /// </summary>
    public class ReorderableListGUI<T>
    {
        private const int MoveTabWidth = ReorderableListLayout.MoveTabWidth;

        private readonly string _name;
        private readonly ReorderableList? _list;
        private readonly List<Column> _assignedColumns = new List<Column>();
        private readonly List<Column> _columns = new List<Column>();
        private readonly string? _error;
        private readonly bool _isReference;

        private Rect _rect;
        private bool _warnedOverflow;

        public ReorderableListGUI(SerializedObject parentObj, string listName, string? displayName = null)
        {
            SerializedProperty? listProperty = parentObj.FindProperty(listName);

            if (listProperty == null)
            {
                Object? owner = parentObj.targetObject;
                _error = $"'{listName}' not found{(owner ? " on " + owner.name : string.Empty)}.";
                Debug.LogError(_error, owner);
                _name = !displayName.IsNullOrEmpty() ? displayName : listName;
                return;
            }

            _isReference = typeof(T) == typeof(Object) || typeof(T).IsSubclassOf(typeof(Object));
            _name = !displayName.IsNullOrEmpty() ? displayName : listProperty.displayName;
            _list = new ReorderableList(parentObj, listProperty, true, true, true, true);
            _list.drawHeaderCallback += OnHeaderGUI;
            _list.drawElementCallback += OnItemGUI;

            UpdateDisplayColumns();
        }

        private bool NeedsTitle => !_isReference && _assignedColumns.Count > 1;

        /// <summary>Adds a column showing the property at <paramref name="propertyPath"/> on each list item.</summary>
        /// <param name="propertyPath">The path to the property on the serialized list item.</param>
        /// <param name="width">The column's width in pixels. If 0 or less, the column shares the flexible space.</param>
        public void AddColumn(string propertyPath, int width = -1)
        {
            AddColumn(propertyPath, null, width);
        }

        /// <summary>Adds a column showing the property at <paramref name="propertyPath"/> on each list item.</summary>
        /// <param name="propertyPath">The path to the property on the serialized list item.</param>
        /// <param name="title">The column title. Defaults to the property's display name.</param>
        /// <param name="width">The column's width in pixels. If 0 or less, the column shares the flexible space.</param>
        public void AddColumn(string propertyPath, string? title, int width = -1)
        {
            if (_list == null)
            {
                return;
            }

            _assignedColumns.Add(new Column(propertyPath, title, width));
            UpdateDisplayColumns();
        }

        /// <summary>Adds a button column that calls a method on each list item. Only enabled in play mode.</summary>
        /// <param name="functionPath">The name of the method on the serialized list item.</param>
        /// <param name="columnName">The column title.</param>
        /// <param name="buttonName">The text on each button.</param>
        /// <param name="width">The column's width in pixels. If 0 or less, the column shares the flexible space.</param>
        public void AddButtonColumn(string functionPath, string columnName, string buttonName, int width = 80)
        {
            if (_list == null)
            {
                return;
            }

            _assignedColumns.Add(new ButtonColumn(functionPath, columnName, buttonName, width));
            UpdateDisplayColumns();
        }

        /// <summary>Sets the height of each element in pixels.</summary>
        public void SetElementHeight(float height)
        {
            if (_list != null)
            {
                _list.elementHeight = height;
            }
        }

        /// <summary>Draws the list. Use this in <c>OnInspectorGUI</c> or other editor OnGUI calls.</summary>
        public void OnGUI()
        {
            if (_error != null || _list == null)
            {
                EditorGUILayout.LabelField(_name, _error, CustomEditorStyle.ErrorLabel);
                return;
            }

            if (NeedsTitle)
            {
                EditorGUILayout.Space();
            }

            _list.serializedProperty.serializedObject.Update();

            UpdateColumnWidths();
            _list.DoLayoutList();

            if (GUI.changed)
            {
                _list.serializedProperty.serializedObject.ApplyModifiedProperties();
                UpdateDisplayColumns();
            }
        }

        private void OnHeaderGUI(Rect rect)
        {
            _rect = rect;
            _rect.width -= MoveTabWidth;

            if (NeedsTitle)
            {
                Rect titleRect = new Rect(_rect.x, _rect.y - EditorGUIUtility.singleLineHeight - EditorGUIUtility.standardVerticalSpacing, _rect.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.LabelField(titleRect, _name, EditorStyles.boldLabel);
            }

            foreach (Column column in _columns)
            {
                column.OnHeaderGUI(_rect);
            }

            _rect.x += MoveTabWidth;
        }

        private void OnItemGUI(Rect rect, int index, bool isActive, bool isFocused)
        {
            _rect.y = rect.y + 2;
            _rect.height = Mathf.Max(_list!.elementHeight - EditorGUIUtility.standardVerticalSpacing, EditorGUIUtility.singleLineHeight);

            bool wasWrapped = EditorStyles.textField.wordWrap;
            EditorStyles.textField.wordWrap = rect.height > EditorGUIUtility.singleLineHeight;
            try
            {
                SerializedProperty itemProperty = _list.serializedProperty.GetArrayElementAtIndex(index);
                SerializedObject? so = null;
                if (_isReference && itemProperty.objectReferenceValue)
                {
                    so = new SerializedObject(itemProperty.objectReferenceValue);
                    so.Update();
                }

                foreach (Column column in _columns)
                {
                    column.OnGUI(itemProperty, _rect, _isReference, so);
                }

                so?.ApplyModifiedProperties();
            }
            finally
            {
                EditorStyles.textField.wordWrap = wasWrapped;
            }
        }

        private void UpdateColumnWidths()
        {
            int controlWidth = (int)EditorGUILayout.GetControlRect(false).width;
            int[] assigned = new int[_columns.Count];
            for (int i = 0; i < assigned.Length; i++)
            {
                assigned[i] = _columns[i].AssignedWidth;
            }

            ReorderableListLayout.Result? layout = ReorderableListLayout.Calculate(controlWidth, assigned);
            if (layout == null)
            {
                return;
            }

            for (int i = 0; i < _columns.Count; i++)
            {
                _columns[i].SetLayout(layout.Value.Offsets[i], layout.Value.Widths[i]);
            }

            // Warn once per overflow, not once per repaint.
            if (layout.Value.Overflowing && !_warnedOverflow)
            {
                Debug.LogWarning($"Not enough space for set columns. ({layout.Value.Leftover})", _list!.serializedProperty.serializedObject.targetObject);
            }

            _warnedOverflow = layout.Value.Overflowing;
        }

        private void UpdateDisplayColumns()
        {
            if (_list == null)
            {
                return;
            }

            _columns.Clear();

            if (_isReference)
            {
                _columns.Add(new Column());
            }

            if (_assignedColumns.Count == 0 && _columns.Count == 0)
            {
                _columns.Add(new Column());
            }

            _columns.AddRange(_assignedColumns);
            foreach (Column column in _columns)
            {
                column.UpdateHeaderName(_list.serializedProperty, _isReference);
            }
        }

        private class ButtonColumn : Column
        {
            private readonly string _buttonName;

            public ButtonColumn(string actionPath, string columnName, string buttonName, int width) : base(actionPath, columnName, width)
            {
                _buttonName = buttonName;
            }

            public override void OnGUI(SerializedProperty itemProperty, Rect rowRect, bool isReference, SerializedObject? so)
            {
                bool wasEnabled = GUI.enabled;
                GUI.enabled = Application.isPlaying;
                try
                {
                    if (GUI.Button(GetRect(rowRect), _buttonName))
                    {
                        RunAction(itemProperty);
                    }
                }
                finally
                {
                    GUI.enabled = wasEnabled;
                }
            }

            private void RunAction(SerializedProperty itemProperty)
            {
                object? obj = itemProperty.GetTargetObject();

                if (obj == null)
                {
                    Debug.LogError("No object found.");
                    return;
                }

                Type type = obj.GetType();
                MethodInfo? action = type.GetMethod(PropertyPath!, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                if (action != null)
                {
                    action.Invoke(obj, null);
                }
                else
                {
                    Debug.LogWarning($"Could not find '{PropertyPath}' function on {type.Name}", itemProperty.serializedObject.targetObject);
                }
            }
        }

        private class Column
        {
            private readonly string? _assignedName;
            private readonly string? _propertyName;

            private string _name = string.Empty;
            private int _width;
            private int _offset;

            public Column()
            {
                AssignedWidth = -1;
            }

            public Column(string? propertyPath, string? name, int width)
            {
                _assignedName = name;
                AssignedWidth = width;
                PropertyPath = propertyPath;
                _propertyName = propertyPath?.Split('.').GetLast();
            }

            public int AssignedWidth { get; }

            protected string? PropertyPath { get; }

            public void SetLayout(int offset, int width)
            {
                _offset = offset;
                _width = width;
            }

            public void OnHeaderGUI(Rect rect)
            {
                int previousIndent = EditorGUI.indentLevel;
                EditorGUI.indentLevel = 0;
                EditorGUI.LabelField(GetRect(rect, MoveTabWidth), _name);
                EditorGUI.indentLevel = previousIndent;
            }

            public void UpdateHeaderName(SerializedProperty listProperty, bool isReference)
            {
                if (!_assignedName.IsNullOrEmpty())
                {
                    _name = _assignedName;
                    return;
                }

                if (_propertyName.IsNullOrEmpty())
                {
                    _name = listProperty.displayName;
                    return;
                }

                if (!isReference)
                {
                    SerializedProperty? property = listProperty.FindPropertyRelative(PropertyPath);
                    if (property != null)
                    {
                        _name = property.displayName;
                        return;
                    }
                }

                _name = _propertyName.ToSpacedName();
            }

            public virtual void OnGUI(SerializedProperty itemProperty, Rect rowRect, bool isReference, SerializedObject? so)
            {
                int previousIndent = EditorGUI.indentLevel;
                EditorGUI.indentLevel = 0;
                try
                {
                    Object context = so == null ? itemProperty.serializedObject.targetObject : so.targetObject;

                    if (PropertyPath.IsNullOrEmpty())
                    {
                        // No property path: this column shows the item itself.
                        OnItemGUI(itemProperty, rowRect, isReference, so);
                    }
                    else if (!isReference)
                    {
                        OnPropertyGUI(itemProperty.FindPropertyRelative(PropertyPath), rowRect, context);
                    }
                    else if (so != null)
                    {
                        OnPropertyGUI(so.FindProperty(PropertyPath), rowRect, context);
                    }
                    else
                    {
                        // A null reference has no properties to show.
                        EditorGUI.LabelField(GetRect(rowRect), "--");
                    }
                }
                finally
                {
                    EditorGUI.indentLevel = previousIndent;
                }
            }

            protected Rect GetRect(Rect rect, int offset = 0)
            {
                return new Rect(rect.x + _offset + offset, rect.y, _width, rect.height);
            }

            private void OnItemGUI(SerializedProperty itemProperty, Rect rowRect, bool isReference, SerializedObject? so)
            {
                if (isReference)
                {
                    OnPropertyGUI(itemProperty, rowRect, itemProperty.serializedObject.targetObject);
                    return;
                }

                string label = itemProperty.displayName;
                if (so != null)
                {
                    SerializedProperty? nameProperty = so.FindProperty("name") ?? so.FindProperty("Name") ?? so.FindProperty("m_Name");
                    if (nameProperty != null)
                    {
                        label = nameProperty.displayName;
                    }
                }

                EditorGUI.LabelField(GetRect(rowRect), label);
            }

            private void OnPropertyGUI(SerializedProperty? property, Rect rowRect, Object context)
            {
                Rect rect = GetRect(rowRect);

                if (property == null)
                {
                    string error = $"'{PropertyPath}' not found";
                    Debug.LogError(error, context);
                    EditorGUI.LabelField(rect, error, CustomEditorStyle.ErrorLabel);
                    return;
                }

                EditorGUI.PropertyField(rect, property, GUIContent.none, false);
            }
        }
    }
}
