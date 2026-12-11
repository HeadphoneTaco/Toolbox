#nullable enable
using System;
using System.Linq;
using NUnit.Framework;

namespace Toolbox.Core.Tests.Editor
{
    public class SmokeTests
    {
        [Test]
        public void AssembliesUnderTestLoad()
        {
            Assert.IsNotNull(FindAssembly("Toolbox.Core"), "Toolbox.Core not loaded");
            Assert.IsNotNull(FindAssembly("Toolbox.Core.Editor"), "Toolbox.Core.Editor not loaded");
        }

        private static object? FindAssembly(string name)
        {
            return AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == name);
        }
    }
}
