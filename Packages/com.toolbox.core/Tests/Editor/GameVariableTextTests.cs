#nullable enable
using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Value to text and back for every game variable type.</summary>
    public class GameVariableTextTests
    {
        private CultureInfo _savedCulture = null!;
        private CultureInfo _savedUiCulture = null!;

        [SetUp]
        public void SetUp()
        {
            _savedCulture = CultureInfo.CurrentCulture;
            _savedUiCulture = CultureInfo.CurrentUICulture;
        }

        [TearDown]
        public void TearDown()
        {
            CultureInfo.CurrentCulture = _savedCulture;
            CultureInfo.CurrentUICulture = _savedUiCulture;
        }

        private static T Make<T>() where T : ScriptableObject
        {
            T v = ScriptableObject.CreateInstance<T>();
            ((BaseGameVariable)(object)v).ResetValue();
            return v;
        }

        [TestCase("en-US")]
        [TestCase("de-DE")]
        [TestCase("fr-FR")]
        public void Float_RoundTrips_InAnyCulture(string culture)
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            GameVariableFloat v = Make<GameVariableFloat>();
            v.Value = 1234.5678f;
            string text = v.ValueString;
            Assert.AreEqual("1234.5678", text);

            GameVariableFloat other = Make<GameVariableFloat>();
            other.ValueString = text;
            Assert.AreEqual(1234.5678f, other.Value);
        }

        [Test]
        public void Float_NonRoundNumber_RoundTripsExactly()
        {
            GameVariableFloat v = Make<GameVariableFloat>();
            v.Value = 0.1f + 0.2f;
            GameVariableFloat other = Make<GameVariableFloat>();
            other.ValueString = v.ValueString;
            Assert.AreEqual(v.Value, other.Value);
        }

        [Test]
        public void Float_GermanDecimalComma_IsRejected_NotMisread()
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            GameVariableFloat v = Make<GameVariableFloat>();
            v.Value = 3f;
            Assert.Throws<FormatException>(() => v.ValueString = "1,5x");
            Assert.AreEqual(3f, v.Value);
        }

        [TestCase("abc")]
        [TestCase("")]
        [TestCase(null)]
        public void Float_BadText_ThrowsAndKeepsValue(string? text)
        {
            GameVariableFloat v = Make<GameVariableFloat>();
            v.Value = 2f;
            Assert.Throws<FormatException>(() => v.ValueString = text!);
            Assert.AreEqual(2f, v.Value);
        }

        [Test]
        public void FloatRange_Parse_ClampsToRange()
        {
            GameVariableFloatRange v = Make<GameVariableFloatRange>();
            v.ValueString = "5";
            Assert.AreEqual(1f, v.Value);
            v.ValueString = "-5";
            Assert.AreEqual(0f, v.Value);
            v.ValueString = "0.25";
            Assert.AreEqual(0.25f, v.Value);
            Assert.AreEqual("0.25", v.ValueString);
        }

        [TestCase("en-US")]
        [TestCase("de-DE")]
        public void Int_RoundTrips_InAnyCulture(string culture)
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            GameVariableInt v = Make<GameVariableInt>();
            v.Value = -1234567;
            Assert.AreEqual("-1234567", v.ValueString);
            GameVariableInt other = Make<GameVariableInt>();
            other.ValueString = v.ValueString;
            Assert.AreEqual(-1234567, other.Value);
        }

        [TestCase("abc")]
        [TestCase("1.5")]
        [TestCase("99999999999")]
        [TestCase("")]
        public void Int_BadText_ThrowsAndKeepsValue(string text)
        {
            GameVariableInt v = Make<GameVariableInt>();
            v.Value = 7;
            Assert.Throws<FormatException>(() => v.ValueString = text);
            Assert.AreEqual(7, v.Value);
        }

        [Test]
        public void Bool_RoundTrips()
        {
            GameVariableBool v = Make<GameVariableBool>();
            v.Value = true;
            Assert.AreEqual("True", v.ValueString);
            GameVariableBool other = Make<GameVariableBool>();
            other.ValueString = v.ValueString;
            Assert.IsTrue(other.Value);
            other.ValueString = "false";
            Assert.IsFalse(other.Value);
        }

        [Test]
        public void Bool_EmptyText_GivesInitialValue()
        {
            GameVariableBool v = Make<GameVariableBool>();
            v.Value = true;
            v.ValueString = "";
            Assert.IsFalse(v.Value);
        }

        [Test]
        public void Bool_BadText_ThrowsAndKeepsValue()
        {
            GameVariableBool v = Make<GameVariableBool>();
            v.Value = true;
            Assert.Throws<FormatException>(() => v.ValueString = "maybe");
            Assert.IsTrue(v.Value);
        }

        [Test]
        public void String_RoundTrips()
        {
            GameVariableString v = Make<GameVariableString>();
            v.ValueString = "hello, wörld 1,5";
            Assert.AreEqual("hello, wörld 1,5", v.Value);
            Assert.AreEqual("hello, wörld 1,5", v.ValueString);
        }

        [Test]
        public void String_Null_ReadsAsNullMarker()
        {
            GameVariableString v = Make<GameVariableString>();
            Assert.AreEqual("--null--", v.ValueString);
        }

        [Test]
        public void Parse_ReturnsValue_WithoutChangingVariable()
        {
            GameVariableInt v = Make<GameVariableInt>();
            v.Value = 3;
            Assert.AreEqual(42, v.Parse("42"));
            Assert.AreEqual(3, v.Value);
        }

        [Test]
        public void Setting_RaisesChangedOnce()
        {
            GameVariableInt v = Make<GameVariableInt>();
            int calls = 0;
            v.Changed += _ => calls++;
            v.ValueString = "9";
            v.ValueString = "9";
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void ObjectTypes_ReadAsNullMarker_AndRejectSettingFromText()
        {
            GameVariableGameObject go = Make<GameVariableGameObject>();
            GameVariableTransform tr = Make<GameVariableTransform>();
            GameVariableCamera cam = Make<GameVariableCamera>();
            Assert.AreEqual("--null--", go.ValueString);
            Assert.AreEqual("--null--", tr.ValueString);
            Assert.AreEqual("--null--", cam.ValueString);
            Assert.Throws<NotSupportedException>(() => go.ValueString = "x");
            Assert.Throws<NotSupportedException>(() => tr.ValueString = "x");
            Assert.Throws<NotSupportedException>(() => cam.ValueString = "x");
        }

        [Test]
        public void PlainEvent_CannotBeSetFromText()
        {
            GameEvent e = ScriptableObject.CreateInstance<GameEvent>();
            Assert.AreEqual("", e.ValueString);
            Assert.Throws<NotSupportedException>(() => e.ValueString = "x");
        }
    }
}
