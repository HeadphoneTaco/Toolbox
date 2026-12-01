#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Colour property ids shared by the motion components that tint materials through property blocks.</summary>
    internal static class MaterialColors
    {
        internal static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int s_BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int s_Color = Shader.PropertyToID("_Color");

        /// <summary>The main colour property: _BaseColor (URP, HDRP) when the shader has it, otherwise _Color, as <c>Material.color</c> does.</summary>
        internal static int Main(Material material)
        {
            return material.HasProperty(s_BaseColor) ? s_BaseColor : s_Color;
        }
    }
}
