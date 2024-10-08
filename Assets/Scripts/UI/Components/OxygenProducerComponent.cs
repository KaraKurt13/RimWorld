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

        public ToggleButton PowerButton;

        private OxygenProducer _oxygenProducer;

        private void Update()
        {
            Refresh();
        }

        public void UpdateProducingValue()
        {
            _oxygenProducer.SetProduceValue = ProductionSlider.value;
            ProductionValue.text = $"{_oxygenProducer.CurrentProduceValue:F1} / {_oxygenProducer.MaxProduceValue}";
        }

        protected override void Draw()
        {
            _oxygenProducer = Engine.Player.InteractedThing.Property as OxygenProducer;
            ProductionValue.text = $"{_oxygenProducer.CurrentProduceValue:F1} / {_oxygenProducer.MaxProduceValue}";
            ProductionSlider.maxValue = _oxygenProducer.MaxProduceValue;
            ProductionSlider.value = _oxygenProducer.SetProduceValue;
            PowerButton.SetState(_oxygenProducer.IsOn);
            var toggle = _oxygenProducer as IPowerControllable;
            PowerButton.On.onClick.AddListener(() =>
            {
                toggle.TurnOff();
                PowerButton.SetState(false);
            });
            PowerButton.Off.onClick.AddListener(() =>
            {
                toggle.TurnOn();
                PowerButton.SetState(true);
            });
            // Add power consumption
        }

        protected override void Refresh()
        {
            ProductionValue.text = $"{_oxygenProducer.CurrentProduceValue:F1} / {_oxygenProducer.MaxProduceValue}";
        }

        protected override void Undraw()
        {
            PowerButton.On.onClick.RemoveAllListeners();
            PowerButton.Off.onClick.RemoveAllListeners();
        }
    }
}