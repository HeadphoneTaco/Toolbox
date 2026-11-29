#nullable enable
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    public static class CreateEditorScriptMenu
    {
        // Kept under Assets/Create (as CoreUtils did) so it shows in the Project window's right-click menu.
        private const string MenuPath = "Assets/Create/C# Editor Script";
        private const int MenuPriority = 81;

        [MenuItem(MenuPath, true, MenuPriority)]
        private static bool Validate()
        {
            EditorScriptPlan plan = PlanForSelection();
            return plan.Status == EditorScriptStatus.Ok;
        }

        [MenuItem(MenuPath, false, MenuPriority)]
        private static void Create()
        {
            EditorScriptPlan plan = PlanForSelection();
            if (plan.Status != EditorScriptStatus.Ok)
            {
                Debug.LogWarning($"Create C# Editor Script: {Describe(plan)}");
                return;
            }

            if (!EditorUtility.DisplayDialog("Confirm script creation", $"Create editor script \"{plan.EditorPath}\" for class \"{plan.ClassName}\"?", "OK", "Cancel"))
            {
                return;
            }

            if (!EditorScriptGenerator.TryWrite(Path.GetFullPath(plan.EditorPath), plan.Text))
            {
                Debug.LogWarning($"Create C# Editor Script: {plan.EditorPath} already exists, nothing written.");
                return;
            }

            AssetDatabase.ImportAsset(plan.EditorPath);
            Debug.Log($"Create C# Editor Script: created {plan.EditorPath}");
            AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<Object>(plan.EditorPath));
        }

        private static EditorScriptPlan PlanForSelection()
        {
            Object selected = Selection.activeObject;
            string path = selected == null ? string.Empty : AssetDatabase.GetAssetPath(selected);
            if (selected is not MonoScript script || !path.EndsWith(".cs"))
            {
                return EditorScriptGenerator.Plan(string.Empty, string.Empty, false, File.Exists);
            }

            System.Type? type = script.GetClass();
            bool supported = type != null && !type.IsAbstract
                && (typeof(MonoBehaviour).IsAssignableFrom(type) || typeof(ScriptableObject).IsAssignableFrom(type));
            return EditorScriptGenerator.Plan(path, script.text, supported, File.Exists);
        }

        private static string Describe(EditorScriptPlan plan)
        {
            return plan.Status switch
            {
                EditorScriptStatus.AlreadyExists => $"{plan.EditorPath} already exists, nothing written.",
                EditorScriptStatus.UnsupportedType => "select a MonoBehaviour or ScriptableObject script.",
                _ => "select a C# script in the Project window.",
            };
        }
    }
}
