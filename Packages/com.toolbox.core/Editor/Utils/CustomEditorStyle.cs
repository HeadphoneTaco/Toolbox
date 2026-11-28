#nullable enable
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Shared editor styles, for both IMGUI and UI Toolkit.</summary>
    public static class CustomEditorStyle
    {
        /// <summary>The colour used for error text.</summary>
        public static readonly Color ErrorColor = Color.red;

        private static GUIStyle? _errorLabel;

        /// <summary>IMGUI style for error text. Only valid to read from inside an OnGUI call.</summary>
        public static GUIStyle ErrorLabel => UnityUtils.GetOrSet(ref _errorLabel, () => new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = ErrorColor },
        })!;

        /// <summary>Gives a UI Toolkit element the error text look.</summary>
        public static void ApplyErrorStyle(VisualElement element)
        {
            element.style.color = ErrorColor;
            element.style.unityFontStyleAndWeight = FontStyle.Bold;
        }

        /// <summary>Creates a UI Toolkit label showing <paramref name="message"/> as an error.</summary>
        public static Label CreateErrorLabel(string message)
        {
            Label label = new Label(message);
            ApplyErrorStyle(label);
            return label;
        }
    }
}
