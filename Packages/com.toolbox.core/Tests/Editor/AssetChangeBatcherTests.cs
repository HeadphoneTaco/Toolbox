#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class AssetChangeBatcherTests
    {
        private List<AssetChanges> _sent = null!;
        private int _scheduled;
        private AssetChangeBatcher _batcher = null!;

        [SetUp]
        public void SetUp()
        {
            _sent = new List<AssetChanges>();
            _scheduled = 0;
            _batcher = new AssetChangeBatcher(c => _sent.Add(c), () => _scheduled++);
        }

        [Test]
        public void TwoAddsBeforeFlush_SendOneMergedDeduplicatedNotice()
        {
            _batcher.Add(new[] { "Assets/A.png", "Assets/B.png" }, new string[0], new string[0], new string[0]);
            _batcher.Add(new[] { "Assets/B.png", "Assets/C.png" }, new[] { "Assets/D.png" }, new string[0], new string[0]);
            Assert.AreEqual(0, _sent.Count);
            Assert.AreEqual(1, _scheduled);

            _batcher.Flush();

            Assert.AreEqual(1, _sent.Count);
            CollectionAssert.AreEquivalent(new[] { "Assets/A.png", "Assets/B.png", "Assets/C.png" }, _sent[0].Imported);
            CollectionAssert.AreEqual(new[] { "Assets/D.png" }, _sent[0].Deleted);
        }

        [Test]
        public void ScriptPath_FlushesAtOnce()
        {
            _batcher.Add(new[] { "Assets/A.png" }, new string[0], new string[0], new string[0]);
            _batcher.Add(new[] { "Assets/Foo.cs" }, new string[0], new string[0], new string[0]);

            Assert.AreEqual(1, _sent.Count);
            CollectionAssert.AreEquivalent(new[] { "Assets/A.png", "Assets/Foo.cs" }, _sent[0].Imported);
            Assert.IsTrue(_sent[0].HasScript);
        }

        [Test]
        public void EmptyBatches_SendNothing()
        {
            _batcher.Add(new string[0], new string[0], new string[0], new string[0]);
            _batcher.Add(null, null, null, null);
            _batcher.Flush();

            Assert.AreEqual(0, _sent.Count);
            Assert.AreEqual(0, _scheduled);
        }

        [Test]
        public void FlushTwice_SendsOnce()
        {
            _batcher.Add(new[] { "Assets/A.png" }, null, null, null);
            _batcher.Flush();
            _batcher.Flush();
            Assert.AreEqual(1, _sent.Count);
        }
    }
}
