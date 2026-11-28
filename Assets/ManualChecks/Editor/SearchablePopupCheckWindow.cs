using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Manual check window for PR #18: opens the searchable pop-up with a grouped list and a Create new entry.</summary>
public class SearchablePopupCheckWindow : EditorWindow
{
    private static readonly string[] Names =
    {
        "Weapons/Sword",
        "Weapons/Bow",
        "Armor/Helmet",
        "Armor/Boots",
        "Potion",
    };

    [MenuItem("Tools/Manual Checks/Searchable Popup")]
    private static void Open()
    {
        GetWindow<SearchablePopupCheckWindow>("Popup Check");
    }

    private void CreateGUI()
    {
        Button grouped = new Button { text = "Open grouped popup" };
        grouped.clicked += () => Show(grouped.worldBound, false);
        rootVisualElement.Add(grouped);

        Button create = new Button { text = "Open popup with Create new" };
        create.clicked += () => Show(create.worldBound, true);
        rootVisualElement.Add(create);
    }

    private static void Show(Rect buttonRect, bool allowCreate)
    {
        GUIContent[] labels = new GUIContent[Names.Length];
        for (int i = 0; i < Names.Length; i++)
        {
            labels[i] = new GUIContent(Names[i]);
        }

        SearchablePopup.ShowAsPopup(
            buttonRect,
            labels,
            0,
            index => Debug.Log($"[PopupCheck] picked index {index}: {Names[index]}"),
            allowCreate ? name => Debug.Log($"[PopupCheck] create requested: {name}") : null);
    }
}
