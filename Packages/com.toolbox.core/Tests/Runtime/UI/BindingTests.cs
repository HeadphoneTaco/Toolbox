#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the ButtonBinding, ToggleBinding, SliderBinding, DropDownBinding and ValueTextBinding components.</summary>
    public class BindingTests
    {
        private readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _made)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            _made.Clear();
        }

        private T Asset<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _made.Add(asset);
            return asset;
        }

        private GameObject Host(string name)
        {
            GameObject go = UiTestUtils.Inactive(name);
            _made.Add(go);
            return go;
        }

        [Test]
        public void Toggle_VariableChangeUpdatesControl()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("toggle");
            Toggle toggle = go.AddComponent<Toggle>();
            ToggleBinding binding = go.AddComponent<ToggleBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_control", toggle);
            go.SetActive(true);

            Assert.IsFalse(toggle.isOn);
            variable.Value = true;
            Assert.IsTrue(toggle.isOn);
            variable.Value = false;
            Assert.IsFalse(toggle.isOn);
        }

        [Test]
        public void Toggle_ControlChangeUpdatesVariable_AndStartsFromVariable()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            variable.Value = true;
            GameObject go = Host("toggle");
            Toggle toggle = go.AddComponent<Toggle>();
            ToggleBinding binding = go.AddComponent<ToggleBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_control", toggle);
            go.SetActive(true);

            Assert.IsTrue(toggle.isOn, "control starts from the variable");
            toggle.isOn = false;
            Assert.IsFalse(variable.Value);
        }

        [Test]
        public void Toggle_DisabledBindingNoLongerListens()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("toggle");
            Toggle toggle = go.AddComponent<Toggle>();
            ToggleBinding binding = go.AddComponent<ToggleBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_control", toggle);
            go.SetActive(true);
            binding.enabled = false;

            variable.Value = true;
            Assert.IsFalse(toggle.isOn);
            toggle.isOn = true;
            variable.Value = false;
            Assert.IsTrue(toggle.isOn, "no handlers left behind after disable");
        }

        private (GameVariableFloatRange variable, Slider slider) MakeSlider()
        {
            GameVariableFloatRange variable = Asset<GameVariableFloatRange>();
            UiTestUtils.Set(variable, "_maxValue", 10f);
            GameObject go = Host("slider");
            Slider slider = go.AddComponent<Slider>();
            SliderBinding binding = go.AddComponent<SliderBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_control", slider);
            variable.Value = 2.5f;
            go.SetActive(true);
            return (variable, slider);
        }

        [Test]
        public void Slider_VariableChangeMovesSlider()
        {
            (GameVariableFloatRange variable, Slider slider) = MakeSlider();
            Assert.AreEqual(0.25f, slider.value, 0.001f, "starts from Progress");
            variable.Value = 7.5f;
            Assert.AreEqual(0.75f, slider.value, 0.001f);
        }

        [Test]
        public void Slider_SliderMoveSetsVariable()
        {
            (GameVariableFloatRange variable, Slider slider) = MakeSlider();
            slider.value = 0.5f;
            Assert.AreEqual(5f, variable.Value, 0.001f);
        }

        [Test]
        public void Slider_WithNonUnitRange_UsesNormalizedPosition()
        {
            (GameVariableFloatRange variable, Slider slider) = MakeSlider();
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 50;
            Assert.AreEqual(5f, variable.Value, 0.001f);
            variable.Value = 10f;
            Assert.AreEqual(100f, slider.value, 0.001f);
        }

        [Test]
        public void Button_ClickRaisesEventAndClickedAndLabelsNothingWithoutLabel()
        {
            GameEvent gameEvent = Asset<GameEvent>();
            GameObject go = Host("button");
            Button button = go.AddComponent<Button>();
            ButtonBinding binding = go.AddComponent<ButtonBinding>();
            UiTestUtils.Set(binding, "_gameEvent", gameEvent);
            UiTestUtils.Set(binding, "_button", button);
            go.SetActive(true);

            int raised = 0;
            int clicked = 0;
            gameEvent.GenericEvent += () => raised++;
            binding.Clicked += _ => clicked++;
            button.onClick.Invoke();

            Assert.AreEqual(1, raised);
            Assert.AreEqual(1, clicked);
            Assert.AreEqual("", binding.Text, "no label gives empty text instead of throwing");

            binding.enabled = false;
            button.onClick.Invoke();
            Assert.AreEqual(1, raised, "disabled binding stops listening");
        }

        [Test]
        public void Button_ClickWithoutEventStillRaisesClicked()
        {
            GameObject go = Host("button");
            Button button = go.AddComponent<Button>();
            ButtonBinding binding = go.AddComponent<ButtonBinding>();
            UiTestUtils.Set(binding, "_button", button);
            go.SetActive(true);
            int clicked = 0;
            binding.Clicked += _ => clicked++;
            button.onClick.Invoke();
            Assert.AreEqual(1, clicked);
        }

        private (GameVariableString variable, TMP_Dropdown dropdown, DropDownBinding binding) MakeDropdown()
        {
            GameVariableString variable = Asset<GameVariableString>();
            variable.Value = "Medium";
            GameObject go = Host("dropdown");
            TMP_Dropdown dropdown = go.AddComponent<TMP_Dropdown>();
            dropdown.options = new List<TMP_Dropdown.OptionData>
            {
                new TMP_Dropdown.OptionData("Low"),
                new TMP_Dropdown.OptionData("Medium"),
                new TMP_Dropdown.OptionData("High")
            };
            DropDownBinding binding = go.AddComponent<DropDownBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_dropdown", dropdown);
            go.SetActive(true);
            return (variable, dropdown, binding);
        }

        [Test]
        public void Dropdown_StartsOnVariableAndFollowsIt()
        {
            (GameVariableString variable, TMP_Dropdown dropdown, DropDownBinding _) = MakeDropdown();
            Assert.AreEqual(1, dropdown.value);
            variable.Value = "high";
            Assert.AreEqual(2, dropdown.value, "match ignores case");
        }

        [Test]
        public void Dropdown_EmptyVariableValue_StaysQuiet_MissingValueWarns()
        {
            (GameVariableString variable, TMP_Dropdown dropdown, DropDownBinding _) = MakeDropdown();

            // An empty value (a variable not set yet, as in edit mode) selects nothing and logs nothing.
            variable.Value = string.Empty;
            Assert.AreEqual(1, dropdown.value, "the selection is left alone");
            UnityEngine.TestTools.LogAssert.NoUnexpectedReceived();

            // A null value (a new variable asset, which reads as "--null--") is just as quiet.
            variable.Value = null!;
            Assert.AreEqual(1, dropdown.value, "the selection is left alone for null too");
            UnityEngine.TestTools.LogAssert.NoUnexpectedReceived();

            // A real value that is not an option still warns.
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Couldn't select dropdown value Ultra"));
            variable.Value = "Ultra";
        }

        [Test]
        public void Dropdown_ChoosingAnOptionSetsVariable()
        {
            (GameVariableString variable, TMP_Dropdown dropdown, DropDownBinding _) = MakeDropdown();
            dropdown.value = 0;
            Assert.AreEqual("Low", variable.Value);
        }

        [Test]
        public void Dropdown_ChangeRaisesOnChangedWithText()
        {
            (GameVariableString variable, TMP_Dropdown _, DropDownBinding binding) = MakeDropdown();
            string? seen = null;
            binding.OnChanged.AddListener(s => seen = s);
            variable.Value = "High";
            Assert.AreEqual("High", seen);
        }

        [Test]
        public void Dropdown_BadOptionTextForNumberVariable_WarnsAndRestoresSelection()
        {
            GameVariableInt variable = Asset<GameVariableInt>();
            variable.Value = 2;
            GameObject go = Host("dropdown");
            TMP_Dropdown dropdown = go.AddComponent<TMP_Dropdown>();
            dropdown.options = new List<TMP_Dropdown.OptionData>
            {
                new TMP_Dropdown.OptionData("1"),
                new TMP_Dropdown.OptionData("2"),
                new TMP_Dropdown.OptionData("three")
            };
            DropDownBinding binding = go.AddComponent<DropDownBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_dropdown", dropdown);
            go.SetActive(true);
            Assert.AreEqual(1, dropdown.value);

            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Couldn't set"));
            dropdown.value = 2;

            Assert.AreEqual(2, variable.Value, "variable unchanged");
        }

        [Test]
        public void ValueText_ShowsValueAndFollowsChanges()
        {
            GameVariableInt variable = Asset<GameVariableInt>();
            variable.Value = 5;
            GameObject go = Host("text");
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            ValueTextBinding binding = go.AddComponent<ValueTextBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_label", label);
            go.SetActive(true);

            Assert.AreEqual("5", label.text);
            string? seen = null;
            binding.OnChanged.AddListener(s => seen = s);
            variable.Value = 12;
            Assert.AreEqual("12", label.text);
            Assert.AreEqual("12", seen);
        }

        [Test]
        public void ValueText_AppliesFormatToNumbers()
        {
            GameVariableFloat variable = Asset<GameVariableFloat>();
            variable.Value = 0.256f;
            GameObject go = Host("text");
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            ValueTextBinding binding = go.AddComponent<ValueTextBinding>();
            UiTestUtils.Set(binding, "_variable", variable);
            UiTestUtils.Set(binding, "_label", label);
            UiTestUtils.Set(binding, "_optionalStringFormat", "0.0");
            go.SetActive(true);
            Assert.AreEqual("0.3", label.text);
        }

        [Test]
        public void ValueText_BadFormatFallsBackToPlainText()
        {
            // "X" (hexadecimal) is not valid for a float, so ToString throws a FormatException.
            GameVariableFloat variable = Asset<GameVariableFloat>();
            variable.Value = 7f;
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Bad number format"));
            Assert.AreEqual("7", ValueTextBinding.Format(variable, "X"));
        }

        [Test]
        public void ValueText_FormatIgnoredForNonNumberVariable()
        {
            GameVariableString variable = Asset<GameVariableString>();
            variable.Value = "abc";
            Assert.AreEqual("abc", ValueTextBinding.Format(variable, "0.0"));
        }

        [Test]
        public void Antialiasing_FollowsVariable_AndStopsWhenDisabled()
        {
            int saved = QualitySettings.antiAliasing;
            try
            {
                GameVariableBool variable = Asset<GameVariableBool>();
                GameObject go = Host("aa");
                AntialiasingOptionBinding binding = go.AddComponent<AntialiasingOptionBinding>();
                UiTestUtils.Set(binding, "_gameVariable", variable);
                go.SetActive(true);

                Assert.AreEqual(0, QualitySettings.antiAliasing);
                variable.Value = true;
                Assert.AreEqual(AntialiasingOptionBinding.AmountFor(true, QualitySettings.GetQualityLevel()), QualitySettings.antiAliasing);
                Assert.Greater(QualitySettings.antiAliasing, 0);
                variable.Value = false;
                Assert.AreEqual(0, QualitySettings.antiAliasing);

                binding.enabled = false;
                variable.Value = true;
                Assert.AreEqual(0, QualitySettings.antiAliasing);
            }
            finally
            {
                QualitySettings.antiAliasing = saved;
            }
        }

        [Test]
        public void Antialiasing_QualityChangeReappliesTheChoice()
        {
            int saved = QualitySettings.antiAliasing;
            try
            {
                GameVariableBool variable = Asset<GameVariableBool>();
                GameVariableInt quality = Asset<GameVariableInt>();
                variable.Value = true;
                GameObject go = Host("aa");
                AntialiasingOptionBinding binding = go.AddComponent<AntialiasingOptionBinding>();
                UiTestUtils.Set(binding, "_gameVariable", variable);
                UiTestUtils.Set(binding, "_qualityLevel", quality);
                go.SetActive(true);

                // A quality switch resets the sample count; the binding must put the player's choice back.
                QualitySettings.antiAliasing = 0;
                quality.Value = 3;
                Assert.Greater(QualitySettings.antiAliasing, 0);
            }
            finally
            {
                QualitySettings.antiAliasing = saved;
            }
        }
    }
}
