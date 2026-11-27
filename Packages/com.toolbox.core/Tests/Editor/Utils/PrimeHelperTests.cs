#nullable enable
using System;
using NUnit.Framework;

namespace Toolbox.Core.Tests.Editor
{
    public class PrimeHelperTests
    {
        [TestCase(2, true)]
        [TestCase(3, true)]
        [TestCase(4, false)]
        [TestCase(9, false)]
        [TestCase(97, true)]
        [TestCase(100, false)]
        public void IsPrime_MatchesKnownValues(int candidate, bool expected)
        {
            Assert.AreEqual(expected, PrimeHelper.IsPrime(candidate));
        }

        [Test]
        public void Primes_TableContainsOnlyPrimes()
        {
            foreach (int prime in PrimeHelper.Primes)
            {
                Assert.IsTrue(PrimeHelper.IsPrime(prime), prime + " should be prime");
            }
        }

        [TestCase(0, 3)]
        [TestCase(7, 7)]
        [TestCase(8, 11)]
        [TestCase(1000, 1103)]
        public void GetPrime_ReturnsSmallestTablePrimeAtLeastMin(int min, int expected)
        {
            Assert.AreEqual(expected, PrimeHelper.GetPrime(min));
        }

        [Test]
        public void GetPrime_BeyondTable_ComputesAPrime()
        {
            int prime = PrimeHelper.GetPrime(7199370);
            Assert.GreaterOrEqual(prime, 7199370);
            Assert.IsTrue(PrimeHelper.IsPrime(prime));
        }

        [Test]
        public void GetPrime_Negative_Throws()
        {
            Assert.Throws<ArgumentException>(() => PrimeHelper.GetPrime(-1));
        }

        [Test]
        public void ExpandPrime_DoublesThenFindsPrime()
        {
            Assert.AreEqual(7, PrimeHelper.ExpandPrime(3));
            Assert.AreEqual(2146435069, PrimeHelper.ExpandPrime(1073741823));
        }
    }
}
