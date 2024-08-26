using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class PowerGenerator : Property, IPowerDevice
    {
        public override PropertyCategoryEnum Category => PropertyCategoryEnum.PowerGenerator;

        public float MaxGenerationValue { get; }

        public abstract float GenerationTick();

        protected PowerGenerator(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}