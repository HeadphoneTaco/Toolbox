#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using Toolbox.Tools.Editor;
using Toolbox.Tools.Tests.PlayMode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Tests.Editor
{
    public class TranscribeWindowTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private TranscribeComponentsWindow? _window;

        [SetUp]
        public void SetUp()
        {
            GameObject source = Make("SourceRoot");
            source.AddComponent<TranscribeTestBehaviour>();
            GameObject arm = Make("Arm", source);
            arm.AddComponent<TranscribeTestBehaviour>();
            Make("Hand", source);
            GameObject tail = Make("Tail", source);
            tail.AddComponent<TranscribeTestBehaviour>();
            GameObject target = Make("TargetRoot");
            Make("hand", target);
            Make("Arm", target);

            _window = ScriptableObject.CreateInstance<TranscribeComponentsWindow>();
            _window.CreateGUI();
            _source = source;
            _target = target;
            _window.SetObjects(source, target);
        }

        [TearDown]
        public void TearDown()
        {
            if (_window != null)
            {
                Object.DestroyImmediate(_window);
            }

            foreach (GameObject go in _created)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
        }

        private GameObject _source = null!;
        private GameObject _target = null!;

        private GameObject Make(string name, GameObject? parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent.transform, false);
            }
            else
            {
                _created.Add(go);
            }

            return go;
        }

        private List<VisualElement> Rows()
        {
            return _window!.Rows!.Children().ToList();
        }

        [Test]
        public void ComponentRowLabelIsTheComponentTypeName()
        {
            List<Label> labels = _window!.Rows!.Query<Label>(TranscribeComponentsWindow.ComponentLabelName).ToList();

            Assert.That(labels, Is.Not.Empty);
            Assert.That(labels.Select(l => l.text), Is.All.EqualTo("TranscribeTestBehaviour"));
        }

        [Test]
        public void HeadingRowShowsSourceAndTarget()
        {
            VisualElement heading = _window!.Rows!.Q(TranscribeComponentsWindow.HeadingRowName);

            Assert.That(heading, Is.Not.Null);
            Assert.That(Rows()[0], Is.SameAs(heading));
            Assert.That(heading.Query<Label>().ToList().Select(l => l.text), Is.EqualTo(new[] { "Source", "Target" }));
        }

        [Test]
        public void EveryArrowButtonHasATooltip()
        {
            List<Button> buttons = _window!.Rows!.Query<Button>(TranscribeComponentsWindow.ArrowButtonName).ToList();

            Assert.That(buttons, Is.Not.Empty);
            Assert.That(buttons.Select(b => b.tooltip), Is.All.Not.Empty);
            Assert.That(buttons.Select(b => b.tooltip), Does.Contain(TranscribeComponentsWindow.CopyComponentTooltip));
            Assert.That(buttons.Select(b => b.tooltip), Does.Contain(TranscribeComponentsWindow.CreateObjectTooltip));
        }

        [Test]
        public void TargetColumnStartsAtTheSameXOnObjectAndComponentRowsAtAnyDepth()
        {
            // Each row is a fixed-width source column, a fixed-width button slot and then the target, with no
            // per-row margin, so equal widths mean the target starts at the same x on every row.
            List<VisualElement> rows = Rows().Skip(1).ToList();
            Assert.That(rows.Count, Is.GreaterThan(3));
            HashSet<float> sourceWidths = new HashSet<float>();
            HashSet<float> slotWidths = new HashSet<float>();
            HashSet<float> indents = new HashSet<float>();
            foreach (VisualElement row in rows)
            {
                Assert.That(row.style.marginLeft.value.value, Is.EqualTo(0f));
                VisualElement column = row.Q(TranscribeComponentsWindow.SourceColumnName);
                Assert.That(row.IndexOf(column), Is.EqualTo(0));
                sourceWidths.Add(column.style.width.value.value);
                slotWidths.Add(row.Q(TranscribeComponentsWindow.ButtonSlotName).style.width.value.value);
                indents.Add(column.style.paddingLeft.value.value);
            }

            Assert.That(sourceWidths, Has.Count.EqualTo(1));
            Assert.That(slotWidths, Has.Count.EqualTo(1));
            Assert.That(indents.Count, Is.GreaterThan(2), "rows should sit at different depths");
        }

        private int PendingLabels()
        {
            return _window!.Rows!.Query<Label>(TranscribeComponentsWindow.WillBeAddedName).ToList().Count;
        }

        [Test]
        public void RefreshButtonExistsWithTooltip()
        {
            Button? button = _window!.rootVisualElement.Q<Button>(TranscribeComponentsWindow.RefreshButtonName);

            Assert.That(button, Is.Not.Null);
            Assert.That(button!.name, Is.EqualTo("refresh"));
            Assert.That(button.tooltip, Is.EqualTo("Rebuild the list from the scene, for example after an undo."));
        }

        [Test]
        public void UndoOfTranscribeAllShowsTheRowsAgainWithoutRefreshingByHand()
        {
            int before = PendingLabels();
            Assert.That(before, Is.GreaterThan(0));
            Undo.IncrementCurrentGroup();
            _window!.TranscribeAll();
            Assert.That(PendingLabels(), Is.LessThan(before));

            Undo.PerformUndo();

            Assert.That(PendingLabels(), Is.EqualTo(before));
        }

        [Test]
        public void RefreshButtonUpdatesRowsAfterTheTargetChangesByAnotherRoute()
        {
            int before = PendingLabels();
            _target.transform.Find("Arm").gameObject.AddComponent<TranscribeTestBehaviour>();
            Assert.That(PendingLabels(), Is.EqualTo(before));

            // The button only calls Refresh, so the test invokes it directly (a click needs a shown panel).
            _window!.Refresh();

            Assert.That(PendingLabels(), Is.EqualTo(before - 1));
        }
    }
}
