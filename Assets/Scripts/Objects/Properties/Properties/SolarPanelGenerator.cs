using Assets.Scripts.Helpers;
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

        private float _generationPerTick;

        public override float GenerationTick() // Change later depending on hom much network can take
        {
            var currentTime = Find.TimeController.CurrentTimeOfDay;

            switch (currentTime)
            {
                case TimeOfDay.Morning:
                    return _lastGenerationValue = _generationPerTick * 0.6f;
                case TimeOfDay.Afternoon:
                    return _lastGenerationValue = _generationPerTick * 1f;
                case TimeOfDay.Evening:
                    return _lastGenerationValue = _generationPerTick * 0.3f;
                case TimeOfDay.Night:
                    return _lastGenerationValue = _generationPerTick * 0f;
            }

            return 0f;
        }

        public SolarPanelGenerator(ExpandoObject parameters, Building building) : base(parameters, building)
        {
        }

        public override void Init()
        {
            _generationPerTick = MaxGenerationValue / TimeController.TicksPerSecond;
        }
    }
}