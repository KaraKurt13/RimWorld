using Assets.Scripts.Helpers;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class BasicHeaterComponent : ComponentBase
    {
        [SerializeField] TextMeshProUGUI _minHeatProducing, _maxHeatProducing, _currentHeatProducing, _setHeatProducing;

        [SerializeField] ToggleButton _powerButton;

        [SerializeField] Slider _slider;

        private BasicHeatProducer _heater;

        private void Update()
        {
            Refresh();
        }

        public void UpdateStepValue()
        {
            var value = Mathf.RoundToInt(_slider.value / 100f) * 100;
            _slider.value = value;
            _heater.SetGeneration = value;
            _setHeatProducing.text = $"{_heater.SetGeneration} HU";
        }

        protected override void Draw()
        {
            _heater = Find.Player.InteractedThing.Property as BasicHeatProducer;
            _minHeatProducing.text = $"Min:\n {_heater.MinHeatGeneration} HU";
            _maxHeatProducing.text = $"Max:\n {_heater.MaxHeatGeneration} HU";
            _currentHeatProducing.text = $"Current:\n {_heater.CurrentGeneration} HU";
            _setHeatProducing.text = $"{_heater.SetGeneration} HU";
            _powerButton.SetState(_heater.IsOn);
            _slider.minValue = _heater.MinHeatGeneration;
            _slider.maxValue = _heater.MaxHeatGeneration;
            _slider.value = _heater.SetGeneration;

            var toggle = _heater as IPowerControllable;
            _powerButton.On.onClick.AddListener(() =>
            {
                toggle.TurnOff();
                _powerButton.SetState(false);
            });
            _powerButton.Off.onClick.AddListener(() =>
            {
                toggle.TurnOn();
                _powerButton.SetState(true);
            });

        }

        protected override void Refresh()
        {
            _currentHeatProducing.text = $"Current:\n {_heater.CurrentGeneration} HU";
            _setHeatProducing.text = $"{_heater.SetGeneration} HU";
        }

        protected override void Undraw()
        {
            _powerButton.On.onClick.RemoveAllListeners();
            _powerButton.Off.onClick.RemoveAllListeners();
        }
    }
}