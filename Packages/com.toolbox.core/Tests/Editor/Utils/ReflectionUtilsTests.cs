#nullable enable
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class ReflectionUtilsTests
    {
        private class Sample
        {
            public int Visible { get; set; } = 3;

            private string Hidden { get; set; } = "secret";

            public string ReadHidden()
            {
                return Hidden;
            }
        }

        [Test]
        public void HasProperty_FindsPublicAndNonPublicProperties()
        {
            Sample sample = new Sample();
            Assert.IsTrue(ReflectionUtils.HasProperty(sample, "Visible"));
            Assert.IsTrue(ReflectionUtils.HasProperty(sample, "Hidden"));
        }

        [Test]
        public void HasProperty_MissingProperty_WarnsOnceAndReturnsFalse()
        {
            Sample sample = new Sample();
            LogAssert.Expect(LogType.Warning, new Regex("Property not found: .*NoSuchThing"));
            Assert.IsFalse(ReflectionUtils.HasProperty(sample, "NoSuchThing"));

            // The miss is cached, so asking again does not warn again.
            Assert.IsFalse(ReflectionUtils.HasProperty(sample, "NoSuchThing"));
        }

        [Test]
        public void GetPropertyType_ReturnsTheDeclaredType()
        {
            Sample sample = new Sample();
            Assert.AreEqual(typeof(int), ReflectionUtils.GetPropertyType(sample, "Visible"));
            Assert.AreEqual(typeof(string), ReflectionUtils.GetPropertyType(sample, "Hidden"));
        }

        [Test]
        public void GetPropertyType_MissingProperty_ReturnsNull()
        {
            LogAssert.Expect(LogType.Warning, new Regex("Property not found: .*Absent"));
            Assert.IsNull(ReflectionUtils.GetPropertyType(new Sample(), "Absent"));
        }

        [Test]
        public void GetAndSetPropertyValue_ReadAndWriteProperties()
        {
            Sample sample = new Sample();
            Assert.AreEqual(3, ReflectionUtils.GetPropertyValue<int>(sample, "Visible"));

            ReflectionUtils.SetPropertyValue(sample, "Visible", 11);
            ReflectionUtils.SetPropertyValue(sample, "Hidden", "changed");

            Assert.AreEqual(11, sample.Visible);
            Assert.AreEqual("changed", sample.ReadHidden());
            Assert.AreEqual("changed", ReflectionUtils.GetPropertyValue<string>(sample, "Hidden"));
        }

        [Test]
        public void GetPropertyValue_MissingProperty_Throws()
        {
            LogAssert.Expect(LogType.Warning, new Regex("Property not found: .*Nope"));
            Assert.Throws<NullReferenceException>(() => ReflectionUtils.GetPropertyValue<int>(new Sample(), "Nope"));
        }
    }
}
