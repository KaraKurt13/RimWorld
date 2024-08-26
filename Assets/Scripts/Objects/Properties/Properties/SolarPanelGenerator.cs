using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SolarPanelGenerator : PowerGenerator
    {
        public override PropertyEnum Type => PropertyEnum.SolarPanelGenerator;

        public override float GenerationTick() // Change later depending on hom much network can take
        {
            var currentTime = Thing.Engine.TimeController.CurrentTimeOfDay;
            switch (currentTime)
            {
                case TimeOfDay.Morning:
                    return MaxGenerationValue * 0.6f;
                case TimeOfDay.Afternoon:
                    return MaxGenerationValue * 1f;
                case TimeOfDay.Evening:
                    return MaxGenerationValue * 0.3f;
                case TimeOfDay.Night:
                    return MaxGenerationValue * 0f;
            }
            return MaxGenerationValue;
        }

        public SolarPanelGenerator(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}