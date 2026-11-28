#nullable enable
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Runtime
{
    public class InspectorAttributeTests
    {
        private class Holder : ScriptableObject
        {
            [ReadOnly] public int Locked;
            [ToggleButton] public bool Switch;
        }

        [Test]
        public void ReadOnly_IsAPropertyAttributeOnTheField()
        {
            FieldInfo field = typeof(Holder).GetField(nameof(Holder.Locked))!;
            Assert.IsInstanceOf<UnityEngine.PropertyAttribute>(field.GetCustomAttribute<ReadOnlyAttribute>());
        }

        [Test]
        public void ToggleButton_IsAPropertyAttributeOnTheField()
        {
            FieldInfo field = typeof(Holder).GetField(nameof(Holder.Switch))!;
            Assert.IsInstanceOf<UnityEngine.PropertyAttribute>(field.GetCustomAttribute<ToggleButtonAttribute>());
        }
    }
}
