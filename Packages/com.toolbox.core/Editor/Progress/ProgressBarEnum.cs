#nullable enable
using System;
using System.Collections.Generic;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// A progress bar whose steps are the members of enum <typeparamref name="T"/>, in declaration order,
    /// each sized by its <see cref="ProgressStepAttribute"/> weight.
    /// </summary>
    public class ProgressBarEnum<T> : ProgressBar where T : IConvertible
    {
        private sealed class StepData
        {
            public StepData(string description, float start, float length)
            {
                Description = description;
                Start = start;
                Length = length;
            }

            public string Description { get; }
            public float Start { get; private set; }
            public float Length { get; private set; }

            public void Normalize(float totalWeight)
            {
                Start /= totalWeight;
                Length /= totalWeight;
            }
        }

        private readonly Dictionary<int, StepData> _stepMap = new Dictionary<int, StepData>();

        public ProgressBarEnum(string title, bool cancelable = false, bool silent = false)
            : base(title, cancelable, silent)
        {
            Init();
        }

        public ProgressBarEnum(ITask parent)
            : base(parent)
        {
            Init();
        }

        internal ProgressBarEnum(string title, bool cancelable, IProgressDisplay display)
            : base(title, cancelable, false, display)
        {
            Init();
        }

        private void Init()
        {
            Type stepType = typeof(T);
            if (!stepType.IsEnum)
            {
                throw new ArgumentException("T must be an enum type");
            }

            string[] names = Enum.GetNames(stepType);
            Array values = Enum.GetValues(stepType);
            float totalWeight = 0.0f;

            for (int i = 0; i < names.Length; i++)
            {
                int value = Convert.ToInt32(values.GetValue(i));
                string description = names[i];
                float weight = 1.0f;

                object[] attributes = stepType.GetMember(names[i])[0].GetCustomAttributes(typeof(ProgressStepAttribute), false);
                if (attributes.Length > 0 && attributes[0] is ProgressStepAttribute progressStep)
                {
                    description = progressStep.Description;
                    weight = progressStep.Weight;
                }

                _stepMap[value] = new StepData(description, totalWeight, weight);
                totalWeight += weight;
            }

            foreach (StepData stepData in _stepMap.Values)
            {
                stepData.Normalize(totalWeight);
            }
        }

        public ITask StartStep(T step)
        {
            int value = step.ToInt32(null);
            if (!_stepMap.TryGetValue(value, out StepData? stepData))
            {
                throw new ArgumentException("Unknown progress step " + step, nameof(step));
            }

            return StartTask(stepData.Description, stepData.Start, stepData.Length);
        }
    }
}
