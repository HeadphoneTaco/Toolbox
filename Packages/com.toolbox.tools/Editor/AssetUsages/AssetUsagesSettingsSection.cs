#nullable enable
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>Adds the Asset Usages switches to the Shared section of the Project Settings "Toolbox" page.</summary>
    internal static class AssetUsagesSettingsSection
    {
        [InitializeOnLoadMethod]
        private static void Register()
        {
            ToolboxSettingsProvider.RegisterSharedSection(Build);
        }

        private static void Build(VisualElement parent)
        {
            AssetUsagesSettings settings = AssetUsagesSettings.instance;
            parent.Add(new Label("Asset Usages") { style = { unityFontStyleAndWeight = FontStyle.Bold } });

            Toggle disable = new Toggle("Disable GUID Database") { name = "disable-guid-database", value = settings.DisableGuidDatabase };
            disable.tooltip = "This stops tracking assets for the 'Asset Usages' window on file import.";
            disable.RegisterValueChangedCallback(evt => GuidDataService.SetDisabled(evt.newValue));
            parent.Add(disable);

            Toggle weekly = new Toggle("Disable Weekly Scan") { name = "disable-weekly-scan", value = settings.DisableWeeklyScans };
            weekly.tooltip = "This stops the weekly database refresh. The weekly scan catches files that were occasionally missed. Disable it to rescan by hand.";
            weekly.RegisterValueChangedCallback(evt =>
            {
                settings.DisableWeeklyScans = evt.newValue;
                settings.SaveSettings();
            });
            parent.Add(weekly);
        }
    }
}
