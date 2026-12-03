#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetUsages;
using UnityEditor;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Tests.Editor
{
    public class AssetUsagesPluginTests
    {
        private const string PluginFolder = "Packages/com.toolbox.tools/Editor/AssetUsages/Plugins/";

        private static PluginImporter Importer(string cpuFolder)
        {
            return (PluginImporter)AssetImporter.GetAtPath(PluginFolder + cpuFolder + "/sqlite3.dll");
        }

        [TestCase("x86_64", "x86_64")]
        [TestCase("ARM64", "ARM64")]
        public void EachSqliteLibraryLoadsOnlyInTheEditorOnItsOwnCpuOnWindows(string folder, string cpu)
        {
            PluginImporter importer = Importer(folder);

            Assert.IsNotNull(importer);
            Assert.IsFalse(importer.GetCompatibleWithAnyPlatform());
            Assert.IsTrue(importer.GetCompatibleWithEditor());
            Assert.IsFalse(importer.GetCompatibleWithPlatform(BuildTarget.StandaloneWindows64));
            Assert.AreEqual(cpu, importer.GetEditorData("CPU"));
            Assert.AreEqual("Windows", importer.GetEditorData("OS"));
        }

        [Test]
        public void TheSettingsPageHoldsTheDatabaseSwitchesInTheSharedSection()
        {
            // Register() runs at load; Build adds the toggles to the shared section of the page.
            ToolboxSettingsProvider provider = new ToolboxSettingsProvider();
            VisualElement root = new VisualElement();

            provider.OnActivate(string.Empty, root);

            Toggle disable = root.Q<Toggle>("disable-guid-database");
            Assert.IsNotNull(disable);
            Assert.AreEqual("Disable GUID Database", disable.label);
            Assert.AreEqual(AssetUsagesSettings.instance.DisableGuidDatabase, disable.value);
            Assert.IsNotNull(root.Q<Toggle>("disable-weekly-scan"));
        }
    }
}
