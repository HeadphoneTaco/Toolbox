using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace Toolbox.Core.Tests.Editor
{
    public class ToolboxSettingsTests
    {
        private bool _original;

        [SetUp]
        public void SetUp()
        {
            _original = Core.Editor.ToolboxSettings.LogAssetImports;
        }

        [TearDown]
        public void TearDown()
        {
            Core.Editor.ToolboxSettings.LogAssetImports = _original;
        }

        [Test]
        public void ProviderIsRegisteredAtProjectToolbox()
        {
            MethodInfo[] methods = TypeCache.GetMethodsWithAttribute<SettingsProviderAttribute>().ToArray();
            bool found = false;
            foreach (MethodInfo method in methods)
            {
                if (method.DeclaringType == typeof(Core.Editor.ToolboxSettingsProvider))
                {
                    SettingsProvider provider = (SettingsProvider)method.Invoke(null, null);
                    Assert.AreEqual("Project/Toolbox", provider.settingsPath);
                    Assert.AreEqual(SettingsScope.Project, provider.scope);
                    found = true;
                }
            }

            Assert.IsTrue(found, "No [SettingsProvider] method found on ToolboxSettingsProvider.");
        }

        [Test]
        public void LogAssetImportsRoundTrips()
        {
            Core.Editor.ToolboxSettings.LogAssetImports = true;
            Assert.IsTrue(Core.Editor.ToolboxSettings.LogAssetImports);
            Assert.IsTrue(Core.Editor.ToolboxUserSettings.instance.LogAssetImports);

            Core.Editor.ToolboxSettings.LogAssetImports = false;
            Assert.IsFalse(Core.Editor.ToolboxSettings.LogAssetImports);
        }

        [Test]
        public void ProjectSettingsHaveSchemaVersion()
        {
            Assert.GreaterOrEqual(Core.Editor.ToolboxProjectSettings.instance.SchemaVersion, 1);
        }

        [Test]
        public void EachSectionSaysWhereItIsSaved()
        {
            Core.Editor.ToolboxSettingsProvider provider = new Core.Editor.ToolboxSettingsProvider();
            VisualElement root = new VisualElement();
            provider.OnActivate(string.Empty, root);

            Label shared = root.Q<Label>("shared-description");
            Label machine = root.Q<Label>("machine-description");
            Assert.IsNotNull(shared);
            Assert.IsNotNull(machine);
            Assert.AreEqual("Saved in this project's ProjectSettings folder. Version control shares these with everyone who works on the project, and with you on your other computers.", shared.text);
            Assert.AreEqual("Saved on this computer only, in your Unity preferences. Each computer keeps its own.", machine.text);
        }
    }
}
