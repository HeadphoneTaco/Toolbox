#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class CreateItemRulesTests
    {
        private static readonly string[] Existing = { "Weapons/Sword", "Bow" };

        [Test]
        public void NewName_IsReturnedTrimmed()
        {
            string? name = CreateItemRules.Validate("  Axe ", Existing, out string problem);

            Assert.That(name, Is.EqualTo("Axe"));
            Assert.That(problem, Is.Empty);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public void BlankName_IsRefused(string? typed)
        {
            // CoreUtils offered "Create" for a whitespace-only search.
            Assert.That(CreateItemRules.Validate(typed, Existing, out string problem), Is.Null);
            Assert.That(problem, Is.Not.Empty);
        }

        [TestCase("bow")]
        [TestCase("BOW ")]
        [TestCase("weapons/sword")]
        public void ExistingName_IsRefusedIgnoringCaseAndSpaces(string typed)
        {
            // CoreUtils compared the untrimmed text, so "bow " offered a duplicate.
            Assert.That(CreateItemRules.Validate(typed, Existing, out string problem), Is.Null);
            Assert.That(problem, Does.Contain("already exists"));
        }

        [Test]
        public void PartOfAnExistingName_IsAllowed()
        {
            Assert.That(CreateItemRules.Validate("Sword", Existing, out _), Is.EqualTo("Sword"));
        }
    }
}
