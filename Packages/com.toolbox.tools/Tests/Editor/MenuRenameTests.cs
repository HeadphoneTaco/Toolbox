#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    public class MenuRenameTests : SceneCommandTestBase
    {
        private static List<Transform?> T(params GameObject[] gos)
        {
            return gos.Select(g => (Transform?)g.transform).ToList();
        }

        [Test]
        public void MenuPaths_UseTheNewNamesAndKeepTheirShortcuts()
        {
            Assert.AreEqual("Tools/Toolbox/Apply Selected Overrides %#a", ToolsMenuPaths.Apply);
            Assert.AreEqual("Tools/Toolbox/Group Selected Objects %#&g", ToolsMenuPaths.Group);
            Assert.AreEqual("Tools/Toolbox/Revert Selected Overrides", ToolsMenuPaths.Revert);
            Assert.AreEqual("Tools/Toolbox/Ungroup Selected Objects #&g", ToolsMenuPaths.Ungroup);
            Assert.AreEqual("Tools/Toolbox/Reset Transform, Keep Children In Place %#z", ToolsMenuPaths.Zero);
            Assert.AreEqual("Tools/Toolbox/Move Pivot To Children Center, Keep Children In Place", ToolsMenuPaths.ZeroToCenter);
            Assert.AreEqual("Tools/Toolbox/Sort Siblings", ToolsMenuPaths.SortSiblings);
        }

        [Test]
        public void UndoNames_MatchTheMenuNames()
        {
            Assert.AreEqual("Group Selected Objects", SceneCommands.GroupUndoName);
            Assert.AreEqual("Ungroup Selected Objects", SceneCommands.UngroupUndoName);
            Assert.AreEqual("Reset Transform, Keep Children In Place", SceneCommands.ZeroUndoName);
            Assert.AreEqual("Move Pivot To Children Center, Keep Children In Place", SceneCommands.ZeroToCenterUndoName);
            Assert.AreEqual("Revert Selected Overrides", PrefabCommands.RevertUndoName);
        }

        [Test]
        public void Group_RecordsTheNewUndoName()
        {
            GameObject a = Make("A");
            SceneCommands.Group(T(a));
            Assert.AreEqual("Group Selected Objects", Undo.GetCurrentGroupName());
        }

        [Test]
        public void Ungroup_RecordsTheNewUndoName()
        {
            GameObject parent = Make("Parent");
            Make("Child", Vector3.zero, parent.transform);
            SceneCommands.Ungroup(new List<GameObject?> { parent });
            Assert.AreEqual("Ungroup Selected Objects", Undo.GetCurrentGroupName());
        }

        [Test]
        public void Zero_RecordsTheNewUndoName()
        {
            SceneCommands.Zero(T(Make("A", new Vector3(1, 0, 0))));
            Assert.AreEqual("Reset Transform, Keep Children In Place", Undo.GetCurrentGroupName());
        }

        [Test]
        public void ZeroToChildrenCenter_RecordsTheNewUndoName()
        {
            SceneCommands.ZeroToChildrenCenter(T(Make("A", new Vector3(1, 0, 0))));
            Assert.AreEqual("Move Pivot To Children Center, Keep Children In Place", Undo.GetCurrentGroupName());
        }

        [Test]
        public void Revert_RecordsTheNewUndoName()
        {
            GameObject instance = MakePrefabInstance();
            instance.transform.localScale = new Vector3(2, 2, 2);
            PrefabCommands.Revert(new List<GameObject?> { instance });
            Assert.AreEqual("Revert Selected Overrides", Undo.GetCurrentGroupName());
        }
    }
}
