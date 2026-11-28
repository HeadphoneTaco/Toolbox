#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/String", order = (int)MenuOrder.VariableString)]
    public class GameVariableString : BaseGameVariable<string> 
    {
        protected override bool TryParse(string? text, out string result)
        {
            result = text!;
            return true;
        }
    }
}
