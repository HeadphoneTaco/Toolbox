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
            overrideName.tooltip = "Changes Unity's window title to show the parts switched on below.";
            // The part switches are listed in the order their parts appear in the title.
            Toggle[] parts =
            {
                PartToggle("Include Administrator", WindowsTitleBar.IsSupported
                        ? "Keeps the prefix Unity adds, such as \"Administrator: \", when it runs as administrator. Off removes it. Changes nothing when Unity is not running as administrator."
                        : "Removing Unity's administrator prefix works on Windows only.",
                    settings.IncludeAdministrator, value => settings.IncludeAdministrator = value, WindowsTitleBar.IsSupported),
                PartToggle("Include Project Name", "Adds the project folder's name to the window title.",
                    settings.IncludeProjectName, value => settings.IncludeProjectName = value),
                PartToggle("Include Scene Name", "Adds the open scene's name to the window title, as Unity shows it.",
                    settings.IncludeSceneName, value => settings.IncludeSceneName = value),
                PartToggle("Include Build Target", "Adds the active build target to the window title, as Unity shows it.",
                    settings.IncludeBuildTarget, value => settings.IncludeBuildTarget = value),
                PartToggle("Include Unity Version", "Adds \"Unity\" and the editor version to the window title.",
                    settings.IncludeUnityVersion, value => settings.IncludeUnityVersion = value),
                PartToggle("Include VC Info", "Adds version control info (or the git branch) to the window title.",
                    settings.IncludeVersionControlInfo, value => settings.IncludeVersionControlInfo = value),
                PartToggle("Include Graphics API", WindowsTitleBar.IsSupported
                        ? "Keeps Unity's graphics API tag, such as <DX12>, at the end of the window title. Off hides it."
                        : "Hiding Unity's graphics API tag works on Windows only.",
                    settings.IncludeGraphicsApi, value => settings.IncludeGraphicsApi = value, WindowsTitleBar.IsSupported),
            };

            overrideName.RegisterValueChangedCallback(evt =>
            {
                settings.OverrideWindowName = evt.newValue;
                settings.SaveSettings();
                foreach (Toggle part in parts)
                {
                    part.SetEnabled(evt.newValue && IsUsable(part));
                }

                UnityEditorTitleChanger.ForceRefresh();
            });
            parent.Add(overrideName);
            foreach (Toggle part in parts)
            {
                part.SetEnabled(settings.OverrideWindowName && IsUsable(part));
                parent.Add(part);
            }
        }

        private static bool IsUsable(Toggle part)
        {
            return part.userData is not false;
        }

        /// <param name="isUsable">False greys the switch out for good, for a part this platform cannot change.</param>
        private static Toggle PartToggle(string label, string tooltip, bool value, System.Action<bool> store, bool isUsable = true)
        {
            Toggle toggle = new Toggle(label) { value = value, tooltip = tooltip, userData = isUsable };
            toggle.RegisterValueChangedCallback(evt =>
            {
                store(evt.newValue);
                TitleChangerSettings.instance.SaveSettings();
                UnityEditorTitleChanger.ForceRefresh();
            });
            return toggle;
        }
    }
}
