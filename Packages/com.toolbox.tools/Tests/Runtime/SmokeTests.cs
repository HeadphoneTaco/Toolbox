#nullable enable
using System;
using System.Linq;
using NUnit.Framework;

namespace Toolbox.Tools.Tests.PlayMode
{
    public class SmokeTests
    {
        [Test]
        public void AssembliesUnderTestLoad()
        {
            Assert.IsNotNull(FindAssembly("Toolbox.Tools"), "Toolbox.Tools not loaded");
            Assert.IsNotNull(FindAssembly("Toolbox.Core"), "Toolbox.Core not loaded");
        }

        private static object? FindAssembly(string name)
        {
            return AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == name);
        }
    }
}
