#nullable enable
using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetUsages;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Debug = UnityEngine.Debug;

namespace Toolbox.Tools.Tests.Editor
{
    public class GuidDataServiceTests : AssetUsagesTestBase
    {
        [Test]
        public void QueriesGoThroughTheBundledSqlite()
        {
            Assert.AreEqual("3.54.1", GuidDataService.SqliteVersion());

            ProcessModule? module = Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
                .FirstOrDefault(m => string.Equals(m.ModuleName, "sqlite3.dll", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(module, "sqlite3.dll is not loaded in the editor process");
            Debug.Log("AssetUsages test: sqlite3.dll loaded from " + module!.FileName);
        }

        [Test]
        public void ImportedAssetsAreStoredWithTheirReferences()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);

            FileEntry user = GuidDataService.LoadUsedBy(new[] { Guid.Parse(TextureGuid) }).Single();
            Assert.AreEqual(QuotedMaterialPath, user.Path);
            Assert.AreEqual(TexturePath, GuidDataService.LoadUsing(new[] { Guid.Parse(user.GuidString) }).Single().Path);
        }

        [Test]
        public void AFullRefreshFindsTheQuotedPathToo()
        {
            GuidDataService.Refresh();

            Assert.AreEqual(QuotedMaterialPath, GuidDataService.LoadUsedBy(new[] { Guid.Parse(TextureGuid) }).Single().Path);
            Assert.IsTrue(GuidDataService.GetFileReferences().Any(f => f.Path == TexturePath));
        }

        [Test]
        public void ADeletedAssetNoLongerUsesAnything()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            Guid texture = Guid.Parse(TextureGuid);
            AssetDatabase.DeleteAsset(QuotedMaterialPath);

            GuidDataService.OnAssetsChanged(new AssetChanges(null, new[] { QuotedMaterialPath }, null, null));

            Assert.IsEmpty(GuidDataService.LoadUsedBy(new[] { texture }));
            Assert.IsEmpty(GuidDataService.GetFileReferences().Where(f => f.Path == TexturePath));
        }

        [Test]
        public void AMovedAssetIsStillUsedByItsUsers()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            Guid texture = Guid.Parse(TextureGuid);
            const string moved = Folder + "/TexMoved.png";
            Assert.IsEmpty(AssetDatabase.MoveAsset(TexturePath, moved));

            GuidDataService.OnAssetsChanged(new AssetChanges(new[] { moved }, null, new[] { TexturePath }, new[] { moved }));

            Assert.AreEqual(QuotedMaterialPath, GuidDataService.LoadUsedBy(new[] { texture }).Single().Path);
            Assert.AreEqual(moved, GuidDataService.LoadFiles(new[] { texture }).Single().Path);
        }

        [Test]
        public void AFolderIsNotStoredAsAFile()
        {
            ImportedChange(Folder);

            Assert.IsEmpty(GuidDataService.LoadFiles(new[] { Guid.Parse(AssetDatabase.AssetPathToGUID(Folder)) }));
        }

        [Test]
        public void TheUpdatedEventFiresAfterAChange()
        {
            int raised = 0;
            Action<AssetChanges> handler = _ => raised++;
            GuidDataService.Updated += handler;
            try
            {
                ImportedChange(TexturePath);
            }
            finally
            {
                GuidDataService.Updated -= handler;
            }

            Assert.AreEqual(1, raised);
        }

        [UnityTest]
        public IEnumerator AnImportReachesTheDatabaseThroughTheAssetChangeHub()
        {
            // No call to the service here: the import's change notice must arrive through AssetChangeHub on its own.
            GuidDataService.TestListensToHub = true;
            Guid texture = Guid.Parse(TextureGuid);
            Assert.IsEmpty(GuidDataService.LoadUsedBy(new[] { texture }));

            AssetDatabase.ImportAsset(QuotedMaterialPath, ImportAssetOptions.ForceUpdate);

            double deadline = EditorApplication.timeSinceStartup + 20;
            while (EditorApplication.timeSinceStartup < deadline && GuidDataService.LoadUsedBy(new[] { texture }).Count == 0)
            {
                yield return null;
            }

            Assert.AreEqual(QuotedMaterialPath, GuidDataService.LoadUsedBy(new[] { texture }).Single().Path);
        }
    }
}
