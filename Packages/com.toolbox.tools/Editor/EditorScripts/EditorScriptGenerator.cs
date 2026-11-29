#nullable enable
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Toolbox.Tools.Editor
{
    public enum EditorScriptStatus
    {
        Ok,
        NotAScript,
        UnsupportedType,
        AlreadyExists,
    }

    public readonly struct EditorScriptPlan
    {
        public EditorScriptPlan(EditorScriptStatus status, string className, string editorClassName, string? namespaceName, string editorPath, string text)
        {
            Status = status;
            ClassName = className;
            EditorClassName = editorClassName;
            Namespace = namespaceName;
            EditorPath = editorPath;
            Text = text;
        }

        public EditorScriptStatus Status { get; }
        public string ClassName { get; }
        public string EditorClassName { get; }
        public string? Namespace { get; }
        public string EditorPath { get; }
        public string Text { get; }
    }

    /// <summary>Builds the text and path of a custom editor script. No menus, no AssetDatabase.</summary>
    public static class EditorScriptGenerator
    {
        private static readonly Regex BlockComment = new Regex(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex NamespaceLine = new Regex(@"^[ \t]*namespace[ \t]+([A-Za-z_][A-Za-z0-9_.]*)[ \t]*(\{|;|//.*)?[ \t\r]*$", RegexOptions.Multiline);

        public static EditorScriptPlan Plan(string scriptPath, string source, bool isSupportedType, Func<string, bool> fileExists)
        {
            if (string.IsNullOrEmpty(scriptPath) || !scriptPath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            {
                return new EditorScriptPlan(EditorScriptStatus.NotAScript, string.Empty, string.Empty, null, string.Empty, string.Empty);
            }

            string className = Path.GetFileNameWithoutExtension(scriptPath);
            string editorClassName = className + "Editor";
            string editorPath = GetEditorPath(scriptPath);
            string? namespaceName = ExtractNamespace(source);

            if (!isSupportedType)
            {
                return new EditorScriptPlan(EditorScriptStatus.UnsupportedType, className, editorClassName, namespaceName, editorPath, string.Empty);
            }

            if (fileExists(editorPath))
            {
                return new EditorScriptPlan(EditorScriptStatus.AlreadyExists, className, editorClassName, namespaceName, editorPath, string.Empty);
            }

            string text = BuildText(className, editorClassName, namespaceName);
            return new EditorScriptPlan(EditorScriptStatus.Ok, className, editorClassName, namespaceName, editorPath, text);
        }

        /// <summary>
        /// Same folder rule as CoreUtils: an "Editor" subfolder next to the script, unless the script
        /// already sits in (or under) a folder named exactly "Editor".
        /// </summary>
        public static string GetEditorPath(string scriptPath)
        {
            string normalized = scriptPath.Replace('\\', '/');
            int slash = normalized.LastIndexOf('/');
            string dir = slash < 0 ? string.Empty : normalized.Substring(0, slash);
            string name = Path.GetFileNameWithoutExtension(normalized) + "Editor.cs";

            bool inEditorFolder = false;
            foreach (string segment in dir.Split('/'))
            {
                if (segment == "Editor")
                {
                    inEditorFolder = true;
                    break;
                }
            }

            string prefix = dir.Length == 0 ? string.Empty : dir + "/";
            return inEditorFolder ? prefix + name : prefix + "Editor/" + name;
        }

        public static string? ExtractNamespace(string source)
        {
            string code = BlockComment.Replace(source, string.Empty);
            Match match = NamespaceLine.Match(code);
            return match.Success ? match.Groups[1].Value : null;
        }

        public static string BuildText(string className, string editorClassName, string? namespaceName)
        {
            var sb = new StringBuilder();
            string indent = namespaceName == null ? string.Empty : "    ";

            sb.Append("#nullable enable\n");
            sb.Append("using UnityEditor;\n");
            sb.Append("using UnityEditor.UIElements;\n");
            sb.Append("using UnityEngine.UIElements;\n");
            sb.Append('\n');
            if (namespaceName != null)
            {
                sb.Append("namespace ").Append(namespaceName).Append('\n');
                sb.Append("{\n");
            }

            sb.Append(indent).Append("[CustomEditor(typeof(").Append(className).Append("))]\n");
            sb.Append(indent).Append("public class ").Append(editorClassName).Append(" : UnityEditor.Editor\n");
            sb.Append(indent).Append("{\n");
            sb.Append(indent).Append("    public override VisualElement CreateInspectorGUI()\n");
            sb.Append(indent).Append("    {\n");
            sb.Append(indent).Append("        VisualElement root = new VisualElement();\n");
            sb.Append(indent).Append("        InspectorElement.FillDefaultInspector(root, serializedObject, this);\n");
            sb.Append(indent).Append("        return root;\n");
            sb.Append(indent).Append("    }\n");
            sb.Append(indent).Append("}\n");
            if (namespaceName != null)
            {
                sb.Append("}\n");
            }

            return sb.ToString();
        }

        /// <summary>Writes the file; returns false (and changes nothing) if it already exists.</summary>
        public static bool TryWrite(string fullPath, string text)
        {
            string? dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            try
            {
                using var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
                using var writer = new StreamWriter(stream, new UTF8Encoding(false));
                writer.Write(text);
                return true;
            }
            catch (IOException) when (File.Exists(fullPath))
            {
                return false;
            }
        }
    }
}
