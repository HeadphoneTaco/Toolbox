#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Float", order = (int)MenuOrder.VariableFloat)]
    public class GameVariableFloat : BaseGameVariable<float>
    {
        protected override string ToText(float value) => value.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

        protected override bool TryParse(string? text, out float result)
        {
            return float.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out result);
        }

        protected override bool AreEqual(float a, float b)
        {
            return a.Approximately(b);
        }
    }
}
