using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class LifecycleRandomTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _created)
            {
                if (go)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
        }

        private GameObject Make(string name)
        {
            GameObject go = new GameObject(name);
            _created.Add(go);
            return go;
        }

        [UnityTest]
        public IEnumerator ShowRandomly_ChanceZero_HidesAll_ChanceOne_ShowsAll()
        {
            Random.InitState(7);
            List<GameObject> zero = new List<GameObject>();
            List<GameObject> one = new List<GameObject>();
            for (int i = 0; i < 20; i++)
            {
                GameObject z = Make("zero");
                z.AddComponent<ShowRandomly>().Chance = 0f;
                zero.Add(z);
                GameObject o = Make("one");
                o.AddComponent<ShowRandomly>().Chance = 1f;
                one.Add(o);
            }

            yield return null;

            Assert.IsTrue(zero.TrueForAll(g => !g.activeSelf));
            Assert.IsTrue(one.TrueForAll(g => g.activeSelf));
        }

        [UnityTest]
        public IEnumerator ShowRandomly_HalfChance_SplitsRoughlyEvenly_AndIsRepeatableWithSameSeed()
        {
            int first = 0;
            for (int run = 0; run < 2; run++)
            {
                Random.InitState(1234);
                List<GameObject> items = new List<GameObject>();
                for (int i = 0; i < 200; i++)
                {
                    GameObject g = Make("half");
                    g.AddComponent<ShowRandomly>().Chance = 0.5f;
                    items.Add(g);
                }

                yield return null;

                int shown = items.FindAll(g => g.activeSelf).Count;
                if (run == 0)
                {
                    first = shown;
                    Assert.That(shown, Is.InRange(60, 140));
                }
                else
                {
                    Assert.AreEqual(first, shown, "same seed gives the same count");
                }

                items.ForEach(Object.DestroyImmediate);
                _created.Clear();
            }
        }

        [Test]
        public void RandomObjectSelection_ExactlyOneActive_EachEnable_AndEveryObjectGetsPicked()
        {
            Random.InitState(99);
            GameObject owner = Make("selector");
            owner.SetActive(false);
            RandomObjectSelection selector = owner.AddComponent<RandomObjectSelection>();
            GameObject[] objects = { Make("a"), Make("b"), Make("c") };
            selector.Objects = objects;

            int[] picks = new int[3];
            for (int n = 0; n < 150; n++)
            {
                owner.SetActive(false);
                owner.SetActive(true);

                int active = 0;
                for (int i = 0; i < objects.Length; i++)
                {
                    if (objects[i].activeSelf)
                    {
                        active++;
                        picks[i]++;
                    }
                }

                Assert.AreEqual(1, active, "exactly one object is shown after each enable");
            }

            Assert.That(picks, Is.All.GreaterThan(0), "each object is chosen at least once");
        }

        [Test]
        public void RandomObjectSelection_EmptyOrNullEntries_DoNotThrow()
        {
            GameObject owner = Make("selector-empty");
            owner.SetActive(false);
            RandomObjectSelection selector = owner.AddComponent<RandomObjectSelection>();

            selector.Objects = new GameObject[0];
            Assert.DoesNotThrow(() => owner.SetActive(true));

            owner.SetActive(false);
            GameObject real = Make("real");
            selector.Objects = new[] { null, real };
            Assert.DoesNotThrow(() => owner.SetActive(true));
        }
    }
}
