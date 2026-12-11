#nullable enable
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class PopupTreeBuilderTests
    {
        private static GUIContent[] Labels(params string[] texts)
        {
            return texts.Select(t => new GUIContent(t)).ToArray();
        }

        [Test]
        public void FlatLabels_BecomeRootLeavesWithTheirIndexes()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("Sword", "Bow"));

            Assert.That(result.Roots.Select(r => r.Name), Is.EqualTo(new[] { "Sword", "Bow" }));
            Assert.That(result.Roots.Select(r => r.Index), Is.EqualTo(new[] { 0, 1 }));
        }

        [Test]
        public void SlashPaths_MakeSharedGroups()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("Weapons/Sword", "Weapons/Bow", "Armor/Helmet"));

            Assert.That(result.Roots.Select(r => r.Name), Is.EqualTo(new[] { "Weapons", "Armor" }));
            Assert.That(result.Roots[0].IsLeaf, Is.False);
            Assert.That(result.Roots[0].Children.Select(c => c.Name), Is.EqualTo(new[] { "Sword", "Bow" }));
            Assert.That(result.Roots[0].Children[1].Index, Is.EqualTo(1));
        }

        [Test]
        public void DeepPaths_NestGroups()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("A/B/C"));

            PopupTreeNode leaf = result.Roots[0].Children[0].Children[0];
            Assert.That(leaf.Name, Is.EqualTo("C"));
            Assert.That(leaf.Path, Is.EqualTo("A/B/C"));
        }

        [Test]
        public void EmptyAndNullLabels_AreSkippedButKeepLaterIndexes()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("One", "", "Three"));

            Assert.That(result.Leaves.Select(l => l.Index), Is.EqualTo(new[] { 0, 2 }));
        }

        [Test]
        public void DuplicatePaths_AreReportedNotAdded()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("A/B", "A/B", "A/C"));

            Assert.That(result.Duplicates, Is.EqualTo(new[] { 1 }));
            Assert.That(result.Leaves.Select(l => l.Index), Is.EqualTo(new[] { 0, 2 }));
        }

        [Test]
        public void EmptySegments_AreIgnoredInsteadOfMakingBlankRows()
        {
            // CoreUtils made a group with an empty name for "A//B" and a blank leaf for "A/".
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("A//B", "C/"));

            Assert.That(result.Leaves.Select(l => l.Path), Is.EqualTo(new[] { "A/B", "C" }));
            Assert.That(result.Roots.Select(r => r.Name), Is.EqualTo(new[] { "A", "C" }));
        }

        [Test]
        public void LeafAndGroupWithTheSameName_BothKeepTheirRows()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(Labels("Tools/Saw", "Tools", "Tools/Saw/Chain"));

            Assert.That(result.Leaves.Select(l => l.Path), Is.EqualTo(new[] { "Tools/Saw", "Tools", "Tools/Saw/Chain" }));
            Assert.That(result.Roots.Count(r => r.Name == "Tools"), Is.EqualTo(2));
        }

        [Test]
        public void AllNull_GivesAnEmptyTree()
        {
            PopupTreeBuilder.Result result = PopupTreeBuilder.Build(new GUIContent[] { null! });

            Assert.That(result.Roots, Is.Empty);
        }
    }
}
