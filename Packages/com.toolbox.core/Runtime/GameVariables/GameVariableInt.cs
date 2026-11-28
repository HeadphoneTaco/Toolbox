#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Int", order = (int)MenuOrder.VariableInt)]
    public class GameVariableInt : BaseGameVariable<int> 
    {
        protected override bool TryParse(string? text, out int result)
        {
            return int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out result);
        }

        protected override string ToText(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
