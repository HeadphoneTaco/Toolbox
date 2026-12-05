#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>The "Project/Toolbox" Project Settings page. Later tools add sections with the Register methods.</summary>
    public class ToolboxSettingsProvider : SettingsProvider
    {
        public const string SettingsPath = "Project/Toolbox";

        private static readonly List<Action<VisualElement>> _sharedSections = new List<Action<VisualElement>>();
        private static readonly List<Action<VisualElement>> _machineSections = new List<Action<VisualElement>>();

        public ToolboxSettingsProvider() : base(SettingsPath, SettingsScope.Project)
        {
            keywords = new[] { "Toolbox", "Log asset imports", "Asset bucket scanning", "ProjectSettings", "Version control", "Unity preferences", "This computer" };
        }

        /// <summary>Adds a builder that fills the "Shared" section. It is saved in the project's ProjectSettings folder, so version control shares it.</summary>
        public static void RegisterSharedSection(Action<VisualElement> build)
        {
            _sharedSections.Add(build);
        }

        /// <summary>Adds a builder that fills the "This machine only" section. It is saved on this computer only, in the Unity preferences.</summary>
        public static void RegisterMachineSection(Action<VisualElement> build)
        {
            _machineSections.Add(build);
        }

        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new ToolboxSettingsProvider();
        }

        public override void OnActivate(string searchContext, VisualElement rootElement)
        {
            VisualElement shared = AddSection(rootElement, "Shared", "shared-description", "Saved in this project's ProjectSettings folder. Version control shares these with everyone who works on the project, and with you on your other computers.");
            if (_sharedSections.Count == 0)
            {
                shared.Add(new Label("No shared settings yet."));
            }

            foreach (Action<VisualElement> build in _sharedSections)
            {
                build(shared);
            }

            VisualElement machine = AddSection(rootElement, "This machine only", "machine-description", "Saved on this computer only, in your Unity preferences. Each computer keeps its own.");
            Toggle logImports = new Toggle("Log asset imports") { value = ToolboxSettings.LogAssetImports };
            logImports.RegisterValueChangedCallback(evt => ToolboxSettings.LogAssetImports = evt.newValue);
            machine.Add(logImports);
            Toggle disableScanning = new Toggle("Disable asset bucket scanning") { value = ToolboxSettings.DisableAssetBucketScanning };
            disableScanning.tooltip = "When on, asset buckets no longer refill themselves when files change. Force Refresh on a bucket still works.";
            disableScanning.RegisterValueChangedCallback(evt => ToolboxSettings.DisableAssetBucketScanning = evt.newValue);
            machine.Add(disableScanning);
            foreach (Action<VisualElement> build in _machineSections)
            {
                build(machine);
            }
        }

        private static VisualElement AddSection(VisualElement root, string title, string descriptionName, string description)
        {
            Label header = new Label(title);
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.style.marginTop = 8;
            root.Add(header);
            Label note = new Label(description);
            note.name = descriptionName;
            note.style.whiteSpace = WhiteSpace.Normal;
            note.style.marginBottom = 4;
            root.Add(note);
            VisualElement body = new VisualElement();
            body.style.marginLeft = 8;
            root.Add(body);
            return body;
        }
    }
}
