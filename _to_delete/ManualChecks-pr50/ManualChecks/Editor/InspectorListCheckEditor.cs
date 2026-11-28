using Toolbox.Core.Editor;
using UnityEditor;

/// <summary>An IMGUI custom editor built on Editor&lt;T&gt;, drawing a [ReadOnly] field and a two-column reorderable list.</summary>
[CustomEditor(typeof(InspectorListCheck))]
public class InspectorListCheckEditor : Editor<InspectorListCheck>
{
    private ReorderableListGUI<ManualCheckItem> _items;

    private void OnEnable()
    {
        _items = new ReorderableListGUI<ManualCheckItem>(serializedObject, "Items");
        _items.AddColumn("Name");
        _items.AddColumn("Count", 60);
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.LabelField("Target", Target.name);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("LockedInImgui"));
        _items.OnGUI();
        serializedObject.ApplyModifiedProperties();
    }
}
