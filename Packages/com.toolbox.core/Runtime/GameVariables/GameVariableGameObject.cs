#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/GameObject", order = (int)MenuOrder.VariableObject)]
    public class GameVariableGameObject : BaseGameVariable<GameObject> 
    {
        /// <summary>Scene objects have no text form, so setting <c>ValueString</c> is not supported (CoreUtils threw NotImplementedException).</summary>
        protected override bool TryParse(string? text, out GameObject result)
        {
            throw new System.NotSupportedException("A GameObject cannot be set from text.");
        }
    }
}
