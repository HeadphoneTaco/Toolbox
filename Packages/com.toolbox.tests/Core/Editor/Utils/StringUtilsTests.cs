#nullable enable
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Toolbox.Core.Tests.Editor
{
    public class StringUtilsTests
    {
        [Test]
        public void ContainsSafe_HonoursComparisonAndEmptySearch()
        {
            Assert.IsTrue("Hello World".ContainsSafe("WORLD", StringComparison.OrdinalIgnoreCase));
            Assert.IsFalse("Hello World".ContainsSafe("WORLD", StringComparison.Ordinal));
            Assert.IsTrue("anything".ContainsSafe("", StringComparison.Ordinal));
            Assert.IsTrue(StringUtils.ContainsSafe(null, null, StringComparison.Ordinal));
            Assert.IsFalse(StringUtils.ContainsSafe(null, "x", StringComparison.Ordinal));
        }

        [Test]
        public void IsNullOrEmpty_ReportsNullAndEmpty()
        {
            Assert.IsTrue(((string?)null).IsNullOrEmpty());
            Assert.IsTrue("".IsNullOrEmpty());
            Assert.IsFalse(" ".IsNullOrEmpty());
        }

        [Test]
        public void SplitNonEmpty_ByString_DropsEmptyEntries()
        {
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, "a::b::::c".SplitNonEmpty("::"));
            Assert.AreEqual(2, "a,,b".SplitNonEmpty(",").Length);
        }

        [Test]
        public void AggregateToString_JoinsWithSeparatorPrependAndAppend()
        {
            Assert.AreEqual("1, 2, 3", new[] { 1, 2, 3 }.AggregateToString());
            Assert.AreEqual("[1|2|3]", new[] { 1, 2, 3 }.AggregateToString("|", null, "[", "]"));
            Assert.AreEqual("<a>, <b>", new[] { "a", "b" }.AggregateToString(s => "<" + s + ">"));
            Assert.AreEqual("", new string[0].AggregateToString());
        }

        [Test]
        public void ContainsRegex_FindsMatches()
        {
            Assert.IsTrue("abc123".ContainsRegex(@"\d+"));
            Assert.IsFalse("abc".ContainsRegex(@"\d+"));
            Assert.IsTrue("ABC".ContainsRegex("abc", RegexOptions.IgnoreCase));
        }

        [Test]
        public void ReplaceRegex_ReplacesAllMatchesAndSupportsGroups()
        {
            Assert.AreEqual("a#b#", "a1b22".ReplaceRegex(@"\d+", "#"));
            Assert.AreEqual("2-1", "1-2".ReplaceRegex(@"(\d)-(\d)", "$2-$1"));
            Assert.AreEqual("x x", "X x".ReplaceRegex("x", "x", RegexOptions.IgnoreCase));
        }

        [Test]
        public void SplitRegex_SplitsOnPattern()
        {
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, "a , b;c".SplitRegex(@"\s*[,;]\s*"));
        }

        [Test]
        public void ReplaceAll_WithComparison_ReplacesEveryOccurrence()
        {
            Assert.AreEqual("x x x", "Foo foo FOO".ReplaceAll("foo", "x", StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual("x foo FOO", "Foo foo FOO".ReplaceAll("Foo", "x", StringComparison.Ordinal));
        }

        [Test]
        public void ObsoleteForwards_ReturnSameResultAsNewMethods()
        {
#pragma warning disable CS0618
            Assert.AreEqual("Hello World".ContainsSafe("WORLD", StringComparison.OrdinalIgnoreCase), StringUtils.Contains("Hello World", "WORLD", StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual("Hello World".ContainsSafe("WORLD", StringComparison.Ordinal), StringUtils.Contains("Hello World", "WORLD", StringComparison.Ordinal));
            Assert.AreEqual(StringUtils.ContainsSafe(null, "x", StringComparison.Ordinal), StringUtils.Contains(null, "x", StringComparison.Ordinal));
            CollectionAssert.AreEqual("a::b::::c".SplitNonEmpty("::"), StringUtils.Split("a::b::::c", "::"));
            Assert.AreEqual("Foo foo FOO".ReplaceAll("foo", "x", StringComparison.OrdinalIgnoreCase), StringUtils.Replace("Foo foo FOO", "foo", "x", StringComparison.OrdinalIgnoreCase));
#pragma warning restore CS0618
        }

        [Test]
        public void ToSpacedName_SplitsCamelCaseAndDropsNumbersAndSingles()
        {
            Assert.AreEqual("Foo Bar Baz", "fooBarBaz".ToSpacedName());
            Assert.AreEqual("My File Name", "my_file-name2".ToSpacedName());
            Assert.AreEqual("My File Name 2", "my_file-name2".ToSpacedName(true, false, false));
            Assert.AreEqual("foo Bar", "fooBar".ToSpacedName(false));
        }

        [Test]
        public void ToCapitalized_CapitalizesEachWord()
        {
            Assert.AreEqual("Hello World", "hello world".ToCapitalized(true));
        }

        [Test]
        public void ToTitleCase_KeepsSmallWordsLower()
        {
            Assert.AreEqual("the Lord of the Rings", "the lord of the rings".ToTitleCase());
        }

        [Test]
        public void ToUnderscored_And_ToKebab_KeepEveryLetter()
        {
            Assert.AreEqual("foo_bar", "FooBar".ToUnderscored());
            Assert.AreEqual("foo_bar", "Foo Bar".ToUnderscored());
            Assert.AreEqual("foo-bar", "FooBar".ToKebab());
            Assert.AreEqual("foo-bar-baz", "FooBarBaz".ToKebab());
        }

        [Test]
        public void FromCamel_AddsSpacesBeforeCapsAndDigits()
        {
            Assert.AreEqual("Foo Bar 2", "fooBar2".FromCamel());
        }

        [Test]
        public void ToCamel_HandlesSymbolsAndFirstLower()
        {
            Assert.AreEqual("FooBar", "foo bar".ToCamel());
            Assert.AreEqual("fooBar", "foo bar".ToCamel(true));
            Assert.AreEqual("FooBarBaz", "foo_bar-baz".ToCamel());
            Assert.AreEqual("a", "A".ToCamel());
            Assert.AreEqual("", "   ".ToCamel());
        }
    }
}
