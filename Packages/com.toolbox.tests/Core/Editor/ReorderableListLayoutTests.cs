#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class ReorderableListLayoutTests
    {
        [Test]
        public void Calculate_FlexibleColumns_ShareTheSpaceEvenly()
        {
            // 215 - 15 - 10 = 190 of room, 5 spacing between two columns, so 92 each.
            ReorderableListLayout.Result? result = ReorderableListLayout.Calculate(215, new[] { -1, -1 });
            Assert.IsNotNull(result);
            Assert.AreEqual(new[] { 92, 92 }, result!.Value.Widths);
            Assert.AreEqual(new[] { 0, 97 }, result.Value.Offsets);
        }

        [Test]
        public void Calculate_FixedColumn_TakesItsWidthAndTheRestIsShared()
        {
            ReorderableListLayout.Result? result = ReorderableListLayout.Calculate(315, new[] { -1, 80, -1 });
            // 315 - 25 = 290, minus 80 = 210, minus 10 spacing = 200, over two flexible columns.
            Assert.AreEqual(new[] { 100, 80, 100 }, result!.Value.Widths);
            Assert.IsFalse(result.Value.Overflowing);
        }

        [Test]
        public void Calculate_NoRoomAtAll_ReturnsNull()
        {
            Assert.IsNull(ReorderableListLayout.Calculate(10, new[] { -1 }));
        }

        [Test]
        public void Calculate_FixedColumnsTooWide_ReportsOverflowAndNeverGoesNegative()
        {
            ReorderableListLayout.Result? result = ReorderableListLayout.Calculate(100, new[] { 200, -1 });
            Assert.IsTrue(result!.Value.Overflowing);
            Assert.AreEqual(new[] { 200, 0 }, result.Value.Widths);
        }

        [Test]
        public void Calculate_OnlyFixedColumns_LeavesFlexWidthUnused()
        {
            ReorderableListLayout.Result? result = ReorderableListLayout.Calculate(300, new[] { 50, 60 });
            Assert.AreEqual(new[] { 50, 60 }, result!.Value.Widths);
            Assert.AreEqual(new[] { 0, 55 }, result.Value.Offsets);
        }
    }

    public class ReorderableListGuiTests
    {
        [Test]
        public void MissingList_LogsErrorAndIgnoresColumnCalls()
        {
            InspectorTestData data = ScriptableObject.CreateInstance<InspectorTestData>();
            try
            {
                LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("'Missing' not found"));
                ReorderableListGUI<InspectorTestData.Item> list = new ReorderableListGUI<InspectorTestData.Item>(new SerializedObject(data), "Missing");

                Assert.DoesNotThrow(() => list.AddColumn("Label"));
                Assert.DoesNotThrow(() => list.AddButtonColumn("Ping", "Ping", "Go"));
                Assert.DoesNotThrow(() => list.SetElementHeight(30f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void ExistingList_BuildsAndAcceptsColumns()
        {
            InspectorTestData data = ScriptableObject.CreateInstance<InspectorTestData>();
            try
            {
                ReorderableListGUI<InspectorTestData.Item> list = new ReorderableListGUI<InspectorTestData.Item>(new SerializedObject(data), "Items");

                Assert.DoesNotThrow(() => list.AddColumn("Label", "Name", 120));
                Assert.DoesNotThrow(() => list.AddColumn("Count"));
                Assert.DoesNotThrow(() => list.AddButtonColumn("Ping", "Action", "Ping"));
                Assert.DoesNotThrow(() => list.SetElementHeight(24f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }
    }
}
