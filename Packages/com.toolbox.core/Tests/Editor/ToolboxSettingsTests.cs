using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;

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
    }
}
