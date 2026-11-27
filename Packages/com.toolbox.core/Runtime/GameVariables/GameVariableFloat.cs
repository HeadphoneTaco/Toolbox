using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Float", order = (int)MenuOrder.VariableFloat)]
    public class GameVariableFloat : BaseGameVariable<float>
    {
        public override string ValueString => GetValue().ToString(System.Globalization.CultureInfo.InvariantCulture);

        protected override bool AreEqual(float a, float b)
        {
            return Mathf.Approximately(a, b);
        }
    }
}
