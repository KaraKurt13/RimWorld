using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class PowerGenerator : Property, IPowerDevice
    {
        public override PropertyCategoryEnum Category => PropertyCategoryEnum.PowerGenerator;

        public float MaxGenerationValue { get; set; }

        protected float _lastGenerationValue;

        public abstract float GenerationTick();

        protected PowerGenerator(ExpandoObject parameters, Thing building) : base(parameters, building)
        {
        }

        public float GetCurrentGenerationPerSecond()
        {
            return _lastGenerationValue * TimeController.TicksPerSecond;
        }
    }
}