#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class GameEventRegistryTests
    {
        private GameVariableInt? _variable;

        [SetUp]
        public void SetUp()
        {
            _variable = MakeVariable(4);
        }

        [TearDown]
        public void TearDown()
        {
            if (_variable != null)
            {
                Object.DestroyImmediate(_variable);
            }
        }

        private static GameVariableInt MakeVariable(int initial)
        {
            GameVariableInt v = ScriptableObject.CreateInstance<GameVariableInt>();
            JsonUtility.FromJsonOverwrite("{\"m_InitialValue\":" + initial + "}", v);
            v.ResetValue();
            return v;
        }

        [Test]
        public void NewAsset_RegistersItself()
        {
            int before = GameEventRegistry.Count;
            GameVariableInt other = MakeVariable(1);
            Assert.AreEqual(before + 1, GameEventRegistry.Count);
            Object.DestroyImmediate(other);
            Assert.AreEqual(before, GameEventRegistry.Count);
        }

        [Test]
        public void ResetAll_RestoresInitialValueAndDropsListeners()
        {
            int calls = 0;
            _variable!.Changed += _ => calls++;
            _variable.GenericEvent += () => calls++;
            _variable.Value = 9;
            Assert.AreEqual(2, calls);

            GameEventRegistry.ResetAll();

            Assert.AreEqual(4, _variable.Value);
            _variable.Value = 10;
            Assert.AreEqual(2, calls, "listeners must be gone after reset");
        }

        [Test]
        public void ResetAll_ResetsLoadedAssetThatIsNotRegistered()
        {
            // Simulates an asset that is loaded but has not run OnEnable (so never registered).
            _variable!.Value = 9;
            GameEventRegistry.Unregister(_variable);
            int before = GameEventRegistry.Count;

            GameEventRegistry.ResetAll();

            Assert.AreEqual(4, _variable.Value);
            Assert.AreEqual(before + 1, GameEventRegistry.Count, "found by scanning loaded assets and registered");
        }

        [Test]
        public void ResetAll_RangeVariable_ClearsLimitListeners()
        {
            GameVariableFloatRange r = ScriptableObject.CreateInstance<GameVariableFloatRange>();
            int fired = 0;
            r.MaxReached += () => fired++;
            GameEventRegistry.ResetAll();
            r.Value = 1;
            Assert.AreEqual(0, fired);
            Object.DestroyImmediate(r);
        }
    }
}
