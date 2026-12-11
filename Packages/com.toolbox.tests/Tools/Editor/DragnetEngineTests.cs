#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Toolbox.Tools.Editor.AssetDragnet;

namespace Toolbox.Tools.Tests.Editor
{
    public class DragnetEngineTests
    {
        private static DragnetRule Rule(string find, string replace, bool onlyChanges = false)
        {
            return new DragnetRule { SearchPattern = find, ReplacePattern = replace, OnlySearchChanges = onlyChanges };
        }

        private static DragnetPlan Plan(IEnumerable<string> paths, params DragnetRule[] rules)
        {
            return DragnetEngine.BuildPlan("Assets", paths, rules);
        }

        [Test]
        public void SingleRuleRenamesAndMoves()
        {
            DragnetPlan plan = Plan(new[] { "Old/a.prefab" }, Rule("^Old/", "New/"));
            Assert.AreEqual(1, plan.Changes.Count);
            Assert.AreEqual("New/a.prefab", plan.Changes[0].DestinationPath);
            Assert.AreEqual("Assets/Old/a.prefab", plan.Changes[0].FullSourcePath);
            Assert.AreEqual("Assets/New/a.prefab", plan.Changes[0].FullDestinationPath);
        }

        [Test]
        public void MatchingIgnoresCase()
        {
            DragnetPlan plan = Plan(new[] { "OLD/a.prefab" }, Rule("^old/", "new/"));
            Assert.AreEqual("new/a.prefab", plan.Changes[0].DestinationPath);
        }

        [Test]
        public void RulesRunInOrder()
        {
            string[] paths = { "a/x.txt" };
            DragnetPlan forward = Plan(paths, Rule("a/", "b/"), Rule("b/", "c/"));
            DragnetPlan reversed = Plan(paths, Rule("b/", "c/"), Rule("a/", "b/"));
            Assert.AreEqual("c/x.txt", forward.Changes[0].DestinationPath);
            Assert.AreEqual("b/x.txt", reversed.Changes[0].DestinationPath);
        }

        [Test]
        public void ReorderingTheRuleListChangesTheResult()
        {
            List<DragnetRule> rules = new List<DragnetRule> { Rule("a/", "b/"), Rule("b/", "c/") };
            Assert.AreEqual("c/x.txt", DragnetEngine.BuildPlan("Assets", new[] { "a/x.txt" }, rules).Changes[0].DestinationPath);

            BaseDragnetConfig.ReorderRule(rules, rules[1], Direction.Top);
            Assert.AreEqual("b/x.txt", DragnetEngine.BuildPlan("Assets", new[] { "a/x.txt" }, rules).Changes[0].DestinationPath);
        }

        [Test]
        public void RecordsWhichRulesChangedThePath()
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt" }, Rule("a/", "b/"), Rule("zzz", "y"), Rule("b/", "c/"));
            DragnetChange change = plan.Changes[0];
            CollectionAssert.AreEqual(new[] { 0, 2 }, change.AppliedRules.ToArray());
            Assert.AreEqual(1, plan.ChangesByRule[0].Count);
            Assert.AreEqual(0, plan.ChangesByRule[1].Count);
            Assert.AreEqual(1, plan.ChangesByRule[2].Count);
            Assert.AreEqual("a/x.txt", change.GetPathBeforeRule(0));
            Assert.AreEqual("b/x.txt", change.GetPathAfterRule(0));
            Assert.AreEqual("b/x.txt", change.GetPathBeforeRule(2));
            Assert.AreEqual("c/x.txt", change.GetPathAfterRule(2));
            StringAssert.Contains("Rule #3 --> c/x.txt", change.GetInfo());
        }

        [Test]
        public void OnlySearchChangesRuleSkipsPathsNothingElseChanged()
        {
            // "keep.txt" matches only the second rule, which only runs on paths an earlier rule changed.
            DragnetPlan plan = Plan(new[] { "a/x.txt", "keep.txt" }, Rule("^a/", "b/"), Rule("txt$", "bin", true));
            Assert.AreEqual(1, plan.Changes.Count);
            Assert.AreEqual("b/x.bin", plan.Changes[0].DestinationPath);
        }

        [Test]
        public void PathMatchedOnlyByAnOnlySearchChangesRuleIsNotPickedUp()
        {
            DragnetPlan plan = Plan(new[] { "a.txt" }, Rule("a", "b", true));
            Assert.AreEqual(0, plan.Changes.Count);
        }

        [Test]
        public void UnchangedMatchesAreNotChanges()
        {
            // Bug fixed: a rule that matches but replaces a path with itself used to leave a no-op move in the list.
            DragnetPlan plan = Plan(new[] { "a/x.txt" }, Rule("(a)", "$1"));
            Assert.AreEqual(0, plan.Changes.Count);
        }

        [Test]
        public void EmptyResultKeepsThePath()
        {
            DragnetPlan plan = Plan(new[] { "a.txt" }, Rule("^a\\.txt$", ""));
            Assert.AreEqual(0, plan.Changes.Count);
        }

        [Test]
        public void ReplacementCanUseCaptureGroups()
        {
            DragnetPlan plan = Plan(new[] { "Tex/hero_01.png" }, Rule("^Tex/(.*)_(\\d+)\\.png$", "Sprites/$2/$1.png"));
            Assert.AreEqual("Sprites/01/hero.png", plan.Changes[0].DestinationPath);
        }

        [Test]
        public void TwoFilesWithTheSameTargetConflict()
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt", "b/x.txt" }, Rule("^[ab]/", "c/"));
            Assert.AreEqual(2, plan.Changes.Count);
            Assert.IsFalse(plan.Changes[0].HasConflict);
            Assert.IsTrue(plan.Changes[1].HasConflict);
            StringAssert.Contains("a/x.txt", plan.Changes[1].ConflictReason);
            Assert.AreEqual(1, plan.ConflictCount);
        }

        [Test]
        public void TargetsDifferingOnlyInCaseConflict()
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt", "b/X.TXT" }, Rule("^[ab]/", "c/"));
            Assert.IsTrue(plan.Changes[1].HasConflict);
        }

        [TestCase("^a/", "../")]
        [TestCase("^a/", "/")]
        [TestCase("^a/", "x//")]
        [TestCase("^a/", "C:/")]
        [TestCase("^a/x", "?")]
        public void TargetsOutsideTheRootAreConflicts(string find, string replace)
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt" }, Rule(find, replace));
            Assert.AreEqual(1, plan.Changes.Count);
            Assert.IsTrue(plan.Changes[0].HasConflict, plan.Changes[0].DestinationPath);
        }

        [Test]
        public void InvalidRegexIsReportedAndIgnored()
        {
            DragnetRule broken = Rule("([unclosed", "x");
            DragnetPlan plan = Plan(new[] { "a/x.txt" }, broken, Rule("a/", "b/"));
            Assert.IsFalse(broken.IsValid);
            Assert.IsNotNull(plan.RuleErrors[0]);
            Assert.IsNull(plan.RuleErrors[1]);
            Assert.AreEqual("b/x.txt", plan.Changes[0].DestinationPath, "The valid rule still runs");
        }

        [Test]
        public void InvalidRegexAloneProducesNoChanges()
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt" }, Rule("(", "x"));
            Assert.AreEqual(0, plan.Changes.Count);
        }

        [Test]
        public void EmptySearchPatternIsAnError()
        {
            DragnetRule rule = Rule("", "x");
            Assert.AreEqual("No search pattern defined.", rule.Error);
            Assert.AreEqual("", rule.Convert("a"));
        }

        [Test]
        public void ChangingThePatternRecompiles()
        {
            // Bug fixed: the compiled regex used to go stale when the pattern field changed without an explicit refresh (undo, asset edits).
            DragnetRule rule = Rule("a", "1");
            Assert.AreEqual("1b", rule.Convert("ab"));
            rule.SearchPattern = "b";
            Assert.AreEqual("a1", rule.Convert("ab"));
            rule.SearchPattern = "(";
            Assert.IsNotNull(rule.Error);
            rule.SearchPattern = "a";
            Assert.IsNull(rule.Error);
        }

        [Test]
        public void ChangesComeInSourceOrder()
        {
            DragnetPlan plan = Plan(new[] { "a1.txt", "a2.txt", "a3.txt" }, Rule("a", "b"));
            CollectionAssert.AreEqual(new[] { "a1.txt", "a2.txt", "a3.txt" }, plan.Changes.Select(c => c.SourcePath).ToArray());
        }

        [Test]
        public void FilterAppliesIncludeThenExcludeAndSorts()
        {
            List<string> result = DragnetEngine.FilterPaths(new[] { "b/two.png", "a/one.png", "a/skip.png", "a/note.txt" }, "\\.png$", "skip", out string? error);
            Assert.IsNull(error);
            CollectionAssert.AreEqual(new[] { "a/one.png", "b/two.png" }, result);
        }

        [Test]
        public void FilterWithInvalidIncludeReportsAnErrorAndReturnsNothing()
        {
            List<string> result = DragnetEngine.FilterPaths(new[] { "a" }, "(", null, out string? error);
            Assert.IsNotNull(error);
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void FilterWithInvalidExcludeReportsAnError()
        {
            List<string> result = DragnetEngine.FilterPaths(new[] { "a" }, null, "[", out string? error);
            Assert.IsNotNull(error);
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void TrimRootKeepsWholeFolderNamesOnly()
        {
            // Bug fixed: "Assets2/x" used to pass an "Assets" prefix test.
            List<string> result = DragnetEngine.TrimRoot(new[] { "Assets/a/x.txt", "Assets2/y.txt", "assets/b.txt", "Assets" }, "Assets");
            CollectionAssert.AreEqual(new[] { "a/x.txt", "b.txt" }, result);
        }

        [Test]
        public void NormalizeRootKeepsALeadingSlash()
        {
            // Bug fixed: Trim('/') also removed the leading slash of an absolute path.
            Assert.AreEqual("/home/me/files", DragnetEngine.NormalizeRoot("/home/me/files/"));
            Assert.AreEqual("C:/data", DragnetEngine.NormalizeRoot("C:\\data\\"));
            Assert.AreEqual("", DragnetEngine.NormalizeRoot(null));
        }

        [Test]
        public void PagingCountsPagesCorrectly()
        {
            // Bug fixed: the original page count was one short for exact multiples and one extra otherwise.
            Assert.AreEqual(1, DragnetPaging.PageCount(0));
            Assert.AreEqual(1, DragnetPaging.PageCount(100));
            Assert.AreEqual(2, DragnetPaging.PageCount(101));
            Assert.AreEqual(3, DragnetPaging.PageCount(250));
            Assert.AreEqual(0, DragnetPaging.ClampPage(-4, 250));
            Assert.AreEqual(2, DragnetPaging.ClampPage(9, 250));
        }

        [Test]
        public void PagingSlicesWithoutOverlap()
        {
            List<int> items = Enumerable.Range(0, 250).ToList();
            Assert.AreEqual(100, DragnetPaging.GetPage(items, 0).Count);
            Assert.AreEqual(100, items.Count - DragnetPaging.GetPage(items, 0).Count - DragnetPaging.GetPage(items, 2).Count);
            Assert.AreEqual(100, DragnetPaging.GetPage(items, 1)[0]);
            Assert.AreEqual(50, DragnetPaging.GetPage(items, 2).Count);
            Assert.AreEqual(249, DragnetPaging.GetPage(items, 99)[49]);
            Assert.AreEqual(0, DragnetPaging.GetPage(new List<int>(), 0).Count);
        }

        [Test]
        public void ReorderClampsAtTheEnds()
        {
            DragnetRule a = Rule("a", "a"), b = Rule("b", "b"), c = Rule("c", "c");
            List<DragnetRule> rules = new List<DragnetRule> { a, b, c };
            BaseDragnetConfig.ReorderRule(rules, a, Direction.Up);
            CollectionAssert.AreEqual(new[] { a, b, c }, rules);
            BaseDragnetConfig.ReorderRule(rules, c, Direction.Down);
            CollectionAssert.AreEqual(new[] { a, b, c }, rules);
            BaseDragnetConfig.ReorderRule(rules, a, Direction.Down);
            CollectionAssert.AreEqual(new[] { b, a, c }, rules);
            BaseDragnetConfig.ReorderRule(rules, b, Direction.Bottom);
            CollectionAssert.AreEqual(new[] { a, c, b }, rules);
            BaseDragnetConfig.ReorderRule(rules, b, Direction.Top);
            CollectionAssert.AreEqual(new[] { b, a, c }, rules);
        }

        [Test]
        public void PreviewTreeGroupsByFolderFoldersFirst()
        {
            DragnetPlan plan = Plan(new[] { "x/b.txt", "x/a.txt", "y.txt", "x/sub/c.txt" }, Rule("^", "N/"));
            DragnetPreviewNode root = DragnetPreviewNode.Build("Assets", plan.Changes);
            Assert.AreEqual("Assets", root.Path);
            Assert.AreEqual(1, root.Children.Count);
            DragnetPreviewNode n = root.Children[0];
            Assert.AreEqual("Assets/N", n.Path);
            CollectionAssert.AreEqual(new[] { "x", "y.txt" }, n.Children.Select(c => c.Name).ToArray());
            DragnetPreviewNode x = n.Children[0];
            CollectionAssert.AreEqual(new[] { "sub", "a.txt", "b.txt" }, x.Children.Select(c => c.Name).ToArray());
            Assert.IsTrue(x.Children[0].IsFolder);
            Assert.IsFalse(x.Children[1].IsFolder);
            Assert.AreEqual("N/x/a.txt", x.Children[1].Change!.DestinationPath);
        }

        [Test]
        public void PreviewTreeKeepsAFolderAndAFileWithTheSameName()
        {
            DragnetPlan plan = Plan(new[] { "p0", "q/r" }, Rule("^q/r$", "p/r"), Rule("^p0$", "p"));
            DragnetPreviewNode root = DragnetPreviewNode.Build("Assets", plan.Changes);
            Assert.AreEqual(2, root.Children.Count);
        }

        [Test]
        public void PreviewTreeShowsBothFilesOfAConflictAndFlagsIt()
        {
            DragnetPlan plan = Plan(new[] { "a/x.txt", "b/x.txt" }, Rule("^[ab]/", "c/"));
            DragnetPreviewNode root = DragnetPreviewNode.Build("Assets", plan.Changes);
            DragnetPreviewNode folder = root.Children[0];
            Assert.AreEqual(2, folder.Children.Count);
            Assert.IsTrue(folder.HasConflict);
            Assert.IsTrue(root.HasConflict);
            Assert.IsFalse(folder.Children[0].HasConflict);
            Assert.IsTrue(folder.Children[1].HasConflict);
        }
    }
}
