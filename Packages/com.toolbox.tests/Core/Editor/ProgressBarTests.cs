#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class ProgressBarTests
    {
        private enum Steps
        {
            [ProgressStep("Load", 1f)] Load,
            [ProgressStep("Process", 2f)] Process,
            [ProgressStep("Save", 1f)] Save,
            Plain,
        }

        private sealed class FakeDisplay : IProgressDisplay
        {
            private readonly bool _advanceClock;

            public FakeDisplay(bool advanceClock = true)
            {
                _advanceClock = advanceClock;
            }

            public readonly List<(string Info, float Progress)> Shown = new List<(string, float)>();
            public bool CancelNext;
            public int ClearCount;
            public double Now { get; private set; }

            public bool Show(string title, string info, float progress, bool cancelable)
            {
                Shown.Add((info, progress));
                if (_advanceClock)
                {
                    Now += 1.0;
                }

                return cancelable && CancelNext;
            }

            public void Clear()
            {
                ClearCount++;
            }
        }

        [Test]
        public void Enum_StepsUseWeightsInDeclarationOrder()
        {
            FakeDisplay display = new FakeDisplay();
            ProgressBarEnum<Steps> bar = new ProgressBarEnum<Steps>("t", false, display);

            ProgressBar.ITask load = bar.StartStep(Steps.Load);
            ProgressBar.ITask process = bar.StartStep(Steps.Process);
            ProgressBar.ITask save = bar.StartStep(Steps.Save);
            ProgressBar.ITask plain = bar.StartStep(Steps.Plain);

            Assert.AreEqual(0f, load.Start, 1e-5f);
            Assert.AreEqual(0.2f, load.Length, 1e-5f);
            Assert.AreEqual(0.2f, process.Start, 1e-5f);
            Assert.AreEqual(0.4f, process.Length, 1e-5f);
            Assert.AreEqual(0.6f, save.Start, 1e-5f);
            Assert.AreEqual(0.8f, plain.Start, 1e-5f);
            Assert.AreEqual(0.2f, plain.Length, 1e-5f);
            Assert.AreEqual("Load", display.Shown[0].Info);
            Assert.AreEqual("Plain", display.Shown[3].Info);
        }

        [Test]
        public void Nested_BarFillsOnlyParentSlice()
        {
            FakeDisplay display = new FakeDisplay();
            ProgressBarCounted outer = new ProgressBarCounted("t", 2, false, display);
            ProgressBar.ITask second = outer.StartStep(1, "second");
            ProgressBarCounted inner = new ProgressBarCounted(second, 2);

            ProgressBar.ITask half = inner.StartStep(1, "half");

            Assert.AreEqual(0.75f, half.Start, 1e-5f);
            Assert.AreEqual(0.25f, half.Length, 1e-5f);
        }

        [Test]
        public void Counted_StepsAreEqualFractions()
        {
            FakeDisplay display = new FakeDisplay();
            ProgressBarCounted bar = new ProgressBarCounted("t", 4, false, display);

            ProgressBar.ITask step = bar.StartStep(3, "four");

            Assert.AreEqual(0.75f, step.Start, 1e-5f);
            Assert.AreEqual(0.25f, step.Length, 1e-5f);
            Assert.AreEqual(0.75f, display.Shown[0].Progress, 1e-5f);
        }

        [Test]
        public void StepDone_ShowsEndOfStep()
        {
            FakeDisplay display = new FakeDisplay();
            ProgressBarCounted bar = new ProgressBarCounted("t", 4, false, display);
            ProgressBar.ITask step = bar.StartStep(1, "two");

            step.Done();

            Assert.AreEqual(0.5f, display.Shown[1].Progress, 1e-5f);
        }

        [Test]
        public void Cancel_RaisesUserCancelledException()
        {
            FakeDisplay display = new FakeDisplay { CancelNext = true };
            ProgressBarCounted bar = new ProgressBarCounted("t", 2, true, display);

            Assert.Throws<ProgressBar.UserCancelledException>(() => bar.StartStep(0, "x"));
        }

        [Test]
        public void NotCancelable_IgnoresCancel()
        {
            FakeDisplay display = new FakeDisplay { CancelNext = true };
            ProgressBarCounted bar = new ProgressBarCounted("t", 2, false, display);

            Assert.DoesNotThrow(() => bar.StartStep(0, "x"));
        }

        [Test]
        public void Updates_AreThrottled()
        {
            FakeDisplay display = new FakeDisplay(false);
            ProgressBarCounted bar = new ProgressBarCounted("t", 10, false, display);

            bar.StartStep(0, "a");
            bar.StartStep(1, "b");

            Assert.AreEqual(1, display.Shown.Count);
        }

        [Test]
        public void Done_ClearsTheBar()
        {
            FakeDisplay display = new FakeDisplay();
            ProgressBarCounted bar = new ProgressBarCounted("t", 2, false, display);

            bar.Done();

            Assert.AreEqual(1, display.ClearCount);
        }

        [Test]
        public void Silent_NeverShowsOrClears()
        {
            ProgressBarCounted bar = new ProgressBarCounted("t", 2, false, true);

            Assert.DoesNotThrow(() =>
            {
                bar.StartStep(0, "x").Done();
                bar.Done();
            });
        }
    }
}
