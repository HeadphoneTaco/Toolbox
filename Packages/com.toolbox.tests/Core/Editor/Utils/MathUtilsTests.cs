#nullable enable
using NUnit.Framework;

namespace Toolbox.Core.Tests.Editor
{
    public class MathUtilsTests
    {
        [TestCase(5, 3, 2)]
        [TestCase(-1, 3, 2)]
        [TestCase(-3, 3, 0)]
        [TestCase(0, 4, 0)]
        public void IntMod_IsNeverNegative(int x, int m, int expected)
        {
            Assert.AreEqual(expected, MathUtils.Mod(x, m));
            Assert.AreEqual(expected, UnityUtils.Mod(x, m));
        }

        [Test]
        public void FloatMod_WrapsNegativeValues()
        {
            Assert.AreEqual(1.5f, MathUtils.Mod(-0.5f, 2f), 1e-6f);
            Assert.AreEqual(0.5f, MathUtils.Mod(2.5f, 2f), 1e-6f);
        }
    }
}
