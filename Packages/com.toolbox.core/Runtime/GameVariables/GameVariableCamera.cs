#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Camera", order = (int)MenuOrder.VariableObject)]
    public class GameVariableCamera : BaseGameVariable<Camera> 
    {
        /// <summary>Scene objects have no text form, so setting <c>ValueString</c> is not supported (CoreUtils threw NotImplementedException).</summary>
        protected override bool TryParse(string? text, out Camera result)
        {
            throw new System.NotSupportedException("A Camera cannot be set from text.");
        }
    }
}
