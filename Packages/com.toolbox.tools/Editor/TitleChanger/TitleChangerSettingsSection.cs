#nullable enable
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>Adds the title changer switches to the "This machine only" part of the Toolbox settings page.</summary>
    internal static class TitleChangerSettingsSection
    {
        [InitializeOnLoadMethod]
        private static void Register()
        {
            ToolboxSettingsProvider.RegisterMachineSection(Build);
        }

        private static void Build(VisualElement parent)
        {
            TitleChangerSettings settings = TitleChangerSettings.instance;
            parent.Add(new Label("Editor Title") { style = { unityFontStyleAndWeight = FontStyle.Bold } });

            Toggle overrideName = new Toggle("Override Window Name") { value = settings.OverrideWindowName };
            overrideName.tooltip = "Changes Unity's window title to show the project folder and Unity version.";
            Toggle includeVc = new Toggle("Include VC Info") { value = settings.IncludeVersionControlInfo };
            includeVc.tooltip = "Adds version control info (or the git branch) to the window title.";
            includeVc.SetEnabled(settings.OverrideWindowName);
            Toggle includeScene = new Toggle("Include Scene Name") { value = settings.IncludeSceneName };
            includeScene.tooltip = "Adds the open scene's name to the window title, as Unity shows it.";
            includeScene.SetEnabled(settings.OverrideWindowName);
            Toggle includeTarget = new Toggle("Include Build Target") { value = settings.IncludeBuildTarget };
            includeTarget.tooltip = "Adds the active build target to the window title, as Unity shows it.";
            includeTarget.SetEnabled(settings.OverrideWindowName);

            overrideName.RegisterValueChangedCallback(evt =>
            {
                settings.OverrideWindowName = evt.newValue;
                settings.SaveSettings();
                includeVc.SetEnabled(evt.newValue);
                includeScene.SetEnabled(evt.newValue);
                includeTarget.SetEnabled(evt.newValue);
                UnityEditorTitleChanger.Refresh();
            });
            includeVc.RegisterValueChangedCallback(evt =>
            {
                settings.IncludeVersionControlInfo = evt.newValue;
                settings.SaveSettings();
                UnityEditorTitleChanger.Refresh();
            });
            includeScene.RegisterValueChangedCallback(evt =>
            {
                settings.IncludeSceneName = evt.newValue;
                settings.SaveSettings();
                UnityEditorTitleChanger.Refresh();
            });
            includeTarget.RegisterValueChangedCallback(evt =>
            {
                settings.IncludeBuildTarget = evt.newValue;
                settings.SaveSettings();
                UnityEditorTitleChanger.Refresh();
            });
            parent.Add(overrideName);
            parent.Add(includeVc);
            parent.Add(includeScene);
            parent.Add(includeTarget);
        }
    }
}
