using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class OxygenProducerComponent : ComponentBase
    {
        public Slider ProductionSlider;

        public TextMeshProUGUI PowerConsumption, ProductionValue;

        private OxygenProducer _oxygenProducer;

        public void UpdateProducingValue()
        {
            _oxygenProducer.CurrentProduceValue = ProductionSlider.value;
            ProductionValue.text = $"{_oxygenProducer.CurrentProduceValue:F1} / {_oxygenProducer.MaxProduceValue}";
        }

        protected override void Draw()
        {
            _oxygenProducer = Engine.Player.InteractedThing.Property as OxygenProducer;
            ProductionValue.text = $"{_oxygenProducer.CurrentProduceValue} / {_oxygenProducer.MaxProduceValue}";
            ProductionSlider.maxValue = _oxygenProducer.MaxProduceValue;
            ProductionSlider.value = _oxygenProducer.CurrentProduceValue;
            // Add power consumption
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            
        }

        public void ToggleOxygenProducer()
        {

        }
    }
}