#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class ColorTests
    {
        private static void AssertColor(Color expected, Color actual, float tolerance = 1e-4f)
        {
            Assert.AreEqual(expected.r, actual.r, tolerance, "r");
            Assert.AreEqual(expected.g, actual.g, tolerance, "g");
            Assert.AreEqual(expected.b, actual.b, tolerance, "b");
            Assert.AreEqual(expected.a, actual.a, tolerance, "a");
        }

        private static readonly Color[] RoundTripColors =
        {
            Color.red, Color.green, Color.blue, Color.white, Color.black, Color.gray,
            new Color(0.2f, 0.4f, 0.8f, 0.5f), new Color(0.9f, 0.3f, 0.1f, 1f), new Color(0.1f, 0.7f, 0.6f, 0.25f)
        };

        [Test]
        public void Hsl_RoundTripsRgb()
        {
            foreach (Color c in RoundTripColors)
            {
                AssertColor(c, ColorHSL.FromRGBA(c).ToRGBA());
                AssertColor(c, new ColorHSL(c).ToRGBA());
            }
        }

        [Test]
        public void Hsl_ImplicitConversionsRoundTrip()
        {
            ColorHSL hsl = new Color(0.2f, 0.4f, 0.8f, 0.5f);
            Color back = hsl;
            AssertColor(new Color(0.2f, 0.4f, 0.8f, 0.5f), back);
        }

        [Test]
        public void Hsl_PureRedHasHueZeroFullSaturationHalfLightness()
        {
            ColorHSL hsl = ColorHSL.FromRGBA(Color.red);
            Assert.AreEqual(0f, hsl.h, 1e-4f);
            Assert.AreEqual(1f, hsl.s, 1e-4f);
            Assert.AreEqual(0.5f, hsl.l, 1e-4f);
            Assert.AreEqual(1f, hsl.a, 1e-4f);
        }

        [Test]
        public void Hsl_PrimaryHues()
        {
            Assert.AreEqual(120f, ColorHSL.FromRGBA(Color.green).h, 1e-3f);
            Assert.AreEqual(240f, ColorHSL.FromRGBA(Color.blue).h, 1e-3f);
        }

        [Test]
        public void Hsl_GreyHasNoSaturation()
        {
            ColorHSL hsl = ColorHSL.FromRGBA(new Color(0.4f, 0.4f, 0.4f));
            Assert.AreEqual(0f, hsl.s);
            Assert.AreEqual(0f, hsl.h);
            Assert.AreEqual(0.4f, hsl.l, 1e-4f);
        }

        [Test]
        public void Hsl_ThreeArgumentConstructorIsOpaque()
        {
            Assert.AreEqual(1f, new ColorHSL(10f, 0.5f, 0.5f).a);
        }

        [Test]
        public void Hsl_LerpInterpolatesEachChannel()
        {
            ColorHSL mid = ColorHSL.Lerp(new ColorHSL(0f, 0f, 0f, 0f), new ColorHSL(100f, 1f, 0.5f, 1f), 0.5f);
            Assert.AreEqual(50f, mid.h, 1e-4f);
            Assert.AreEqual(0.5f, mid.s, 1e-4f);
            Assert.AreEqual(0.25f, mid.l, 1e-4f);
            Assert.AreEqual(0.5f, mid.a, 1e-4f);
        }

        [Test]
        public void Colors_NamedValuesMatchTheirDefinitions()
        {
            AssertColor(new Color(1f, 0f, 0f, 1f), Colors.Red);
            AssertColor(new Color(0f, 0f, 0f, 0f), Colors.Transparent);
            AssertColor(new Color32(255, 90, 90, 255), Colors.LightRed);
            AssertColor(new Color32(168, 187, 25, 255), Colors.Extended.AcidGreen);
        }

        [Test]
        public void Colors_SetAlphaAndFaded()
        {
            Assert.AreEqual(0.3f, Colors.Red.SetAlpha(0.3f).a, 1e-6f);
            Assert.AreEqual(0.6f, Color.white.Faded(0.4f).a, 1e-6f);
            Assert.AreEqual(0f, Color.white.Faded(5f).a, 1e-6f);
        }

        [Test]
        public void Colors_SaturationHelpers()
        {
            Color muted = new Color(0.6f, 0.4f, 0.4f);
            Assert.AreEqual(1f, ColorHSL.FromRGBA(muted.Saturated()).s, 1e-3f);
            Assert.AreEqual(0f, ColorHSL.FromRGBA(muted.Desaturated()).s, 1e-3f);
            float baseSaturation = ColorHSL.FromRGBA(muted).s;
            Assert.AreEqual(baseSaturation + 0.1f, ColorHSL.FromRGBA(muted.Saturated(0.1f)).s, 1e-3f);
            Assert.AreEqual(baseSaturation - 0.1f, ColorHSL.FromRGBA(muted.Desaturated(0.1f)).s, 1e-3f);
        }

        [Test]
        public void Colors_LightnessHelpers()
        {
            Color c = new Color(0.6f, 0.4f, 0.4f);
            float l = ColorHSL.FromRGBA(c).l;
            Assert.AreEqual(1f, ColorHSL.FromRGBA(c.Lightened()).l, 1e-3f);
            Assert.AreEqual(0f, ColorHSL.FromRGBA(c.Darkened()).l, 1e-3f);
            Assert.AreEqual(l + 0.1f, ColorHSL.FromRGBA(c.Lightened(0.1f)).l, 1e-3f);
            Assert.AreEqual(l - 0.1f, ColorHSL.FromRGBA(c.Darkened(0.1f)).l, 1e-3f);
        }

        [Test]
        public void Colors_ModifiedWrapsHueAndClampsOthers()
        {
            ColorHSL result = ColorHSL.FromRGBA(Color.red.Modified(hueDelta: 120f));
            Assert.AreEqual(120f, result.h, 1e-3f);
            ColorHSL wrapped = ColorHSL.FromRGBA(Color.blue.Modified(hueDelta: 180f));
            Assert.AreEqual(60f, wrapped.h, 1e-3f);
            Assert.AreEqual(1f, Color.red.Modified(alphaDelta: 5f).a, 1e-6f);
        }

        [Test]
        public void Colors_RandomUsesTheGivenAlpha()
        {
            Color c = Colors.Random(0.25f);
            Assert.AreEqual(0.25f, c.a, 1e-6f);
            Assert.That(c.r, Is.InRange(0f, 1f));
        }

        [Test]
        public void ToHexStringRGBA_FormatsEightDigits()
        {
            Assert.AreEqual("FF0000FF", Color.red.ToHexStringRGBA());
            Assert.AreEqual("00000000", Colors.Transparent.ToHexStringRGBA());
        }

        [Test]
        public void Color32_ToIntRoundTrips()
        {
            Color32 c = new Color32(10, 20, 30, 40);
            Color32 back = c.ToInt().ToColor32();
            Assert.AreEqual(c.r, back.r);
            Assert.AreEqual(c.g, back.g);
            Assert.AreEqual(c.b, back.b);
            Assert.AreEqual(c.a, back.a);
        }
    }
}
