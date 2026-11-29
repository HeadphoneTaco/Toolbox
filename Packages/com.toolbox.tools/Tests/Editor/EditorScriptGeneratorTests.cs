#nullable enable
using System.IO;
using NUnit.Framework;
using Toolbox.Tools.Editor;

namespace Toolbox.Tools.Tests.Editor
{
    public class EditorScriptGeneratorTests
    {
        private static bool Never(string path) => false;

        [Test]
        public void WithNamespace_WrapsEditorInSameNamespace()
        {
            string source = "using UnityEngine;\nnamespace My.Game\n{\n    public class Foo : MonoBehaviour { }\n}\n";
            EditorScriptPlan plan = EditorScriptGenerator.Plan("Assets/Foo.cs", source, true, Never);
            Assert.AreEqual(EditorScriptStatus.Ok, plan.Status);
            Assert.AreEqual("My.Game", plan.Namespace);
            StringAssert.Contains("namespace My.Game\n{\n    [CustomEditor(typeof(Foo))]\n    public class FooEditor : UnityEditor.Editor\n", plan.Text);
            Assert.IsTrue(plan.Text.EndsWith("    }\n}\n"));
        }

        [Test]
        public void WithoutNamespace_HasNoNamespaceBlock()
        {
            EditorScriptPlan plan = EditorScriptGenerator.Plan("Assets/Foo.cs", "public class Foo : UnityEngine.MonoBehaviour { }", true, Never);
            Assert.IsNull(plan.Namespace);
            StringAssert.DoesNotContain("namespace", plan.Text);
            StringAssert.Contains("\n[CustomEditor(typeof(Foo))]\npublic class FooEditor : UnityEditor.Editor\n{\n", plan.Text);
        }

        [Test]
        public void GeneratedText_FollowsHouseStyle()
        {
            string text = EditorScriptGenerator.Plan("Assets/Foo.cs", "", true, Never).Text;
            Assert.IsTrue(text.StartsWith("#nullable enable\n"));
            StringAssert.Contains("CreateInspectorGUI", text);
            StringAssert.DoesNotContain("OnInspectorGUI", text);
            StringAssert.DoesNotContain("\t", text);
            StringAssert.DoesNotContain(") {", text);
        }

        [Test]
        public void NamespaceInCommentOrBlockComment_IsIgnored()
        {
            // Regression: CoreUtils matched any line containing "namespace", including comments.
            string source = "// the namespace is elsewhere\n/* namespace Fake\n{ */\npublic class Foo { }\n";
            Assert.IsNull(EditorScriptGenerator.ExtractNamespace(source));
        }

        [Test]
        public void FileScopedNamespace_IsExtractedWithoutSemicolon()
        {
            // Regression: CoreUtils copied the whole line and produced "namespace X;\n{".
            Assert.AreEqual("A.B", EditorScriptGenerator.ExtractNamespace("namespace A.B;\npublic class Foo { }"));
        }

        [Test]
        public void BraceOnSameLine_IsExtracted()
        {
            Assert.AreEqual("A.B", EditorScriptGenerator.ExtractNamespace("namespace A.B {\n}"));
        }

        [Test]
        public void ScriptNotInEditorFolder_GoesToEditorSubfolder()
        {
            Assert.AreEqual("Assets/Scripts/Editor/FooEditor.cs", EditorScriptGenerator.GetEditorPath("Assets/Scripts/Foo.cs"));
        }

        [Test]
        public void ScriptInEditorFolder_StaysInSameFolder()
        {
            Assert.AreEqual("Assets/Editor/FooEditor.cs", EditorScriptGenerator.GetEditorPath("Assets/Editor/Foo.cs"));
            Assert.AreEqual("Assets/Editor/Sub/FooEditor.cs", EditorScriptGenerator.GetEditorPath("Assets/Editor/Sub/Foo.cs"));
        }

        [Test]
        public void FolderNamedLikeEditorButNotEditor_StillGetsEditorSubfolder()
        {
            // Regression: CoreUtils used Contains("/Editor"), so "EditorTools" or "Editors" counted as Editor.
            Assert.AreEqual("Assets/EditorTools/Editor/FooEditor.cs", EditorScriptGenerator.GetEditorPath("Assets/EditorTools/Foo.cs"));
            Assert.AreEqual("Assets/Editors/Editor/FooEditor.cs", EditorScriptGenerator.GetEditorPath("Assets/Editors/Foo.cs"));
        }

        [Test]
        public void ExistingTarget_IsRefused()
        {
            EditorScriptPlan plan = EditorScriptGenerator.Plan("Assets/Foo.cs", "", true, p => p == "Assets/Editor/FooEditor.cs");
            Assert.AreEqual(EditorScriptStatus.AlreadyExists, plan.Status);
            Assert.AreEqual(string.Empty, plan.Text);
        }

        [Test]
        public void UnsupportedType_IsRefused()
        {
            Assert.AreEqual(EditorScriptStatus.UnsupportedType, EditorScriptGenerator.Plan("Assets/Foo.cs", "", false, Never).Status);
        }

        [Test]
        public void NonScript_IsRefused()
        {
            Assert.AreEqual(EditorScriptStatus.NotAScript, EditorScriptGenerator.Plan("Assets/Foo.txt", "", true, Never).Status);
            Assert.AreEqual(EditorScriptStatus.NotAScript, EditorScriptGenerator.Plan("", "", true, Never).Status);
        }

        [Test]
        public void TryWrite_CreatesFolderAndRefusesOverwrite()
        {
            string dir = Path.Combine(Path.GetTempPath(), "toolbox-pr43-" + System.Guid.NewGuid().ToString("N"));
            string file = Path.Combine(dir, "Editor", "FooEditor.cs");
            try
            {
                Assert.IsTrue(EditorScriptGenerator.TryWrite(file, "first"));
                Assert.IsFalse(EditorScriptGenerator.TryWrite(file, "second"));
                Assert.AreEqual("first", File.ReadAllText(file));
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
