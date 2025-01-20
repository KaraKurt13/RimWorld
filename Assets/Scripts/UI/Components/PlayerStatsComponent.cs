using Assets.Scripts.Helpers;
using Assets.Scripts.Main.AIAgression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class PlayerStatsComponent : ComponentBase
    {
        public Slider Health, Satiation, Hydration, Oxygen;

        public Image TemperatureEffect;

        private void Update()
        {
            var stats = Engine.Player.Stats;
            Satiation.value = stats.Satiation / stats.MaxSatiation;
            Hydration.value =  stats.Hydration / stats.MaxHydration;
            Oxygen.value = stats.Oxygen / stats.MaxOxygen;
            UpdateTemperatureEffect(stats.TemperatureStatus);
            UpdateAggressionLevel();
        }

        [SerializeField] Sprite _freezingSprite, _overheatSprite;

        private void UpdateTemperatureEffect(PlayerTemperatureStatus status)
        {
            switch (status)
            {
                case PlayerTemperatureStatus.ExtremeFreezing:
                    ApplyTemperatureEffect(_freezingSprite, 1f);
                    break;
                case PlayerTemperatureStatus.Freezing:
                    ApplyTemperatureEffect(_freezingSprite, 0.5f);
                    break;
                case PlayerTemperatureStatus.Stable:
                    TemperatureEffect.enabled = false;
                    break;
                case PlayerTemperatureStatus.Overheat:
                    ApplyTemperatureEffect(_overheatSprite, 0.5f);
                    break;
                case PlayerTemperatureStatus.ExtremeOverheat:
                    ApplyTemperatureEffect(_overheatSprite, 1f);
                    break;
            }
        }

        private void ApplyTemperatureEffect(Sprite sprite, float alpha)
        {
            var color = TemperatureEffect.color;

            TemperatureEffect.enabled = true;
            color.a = alpha;
            TemperatureEffect.color = color;
            TemperatureEffect.sprite = sprite;
        }

        protected override void Draw()
        {
            
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
        }

        // Later move to terminal

        [SerializeField]
        private TextMeshProUGUI _aggressionLevel, _aggressionProgressText;

        [SerializeField]
        private Slider _aggressionProgressBar;

        private AIAggressionController _aggressionController;

        private void UpdateAggressionLevel() 
        {
            _aggressionLevel.text = _aggressionController.CurrentAggressionLevel.ToString();
            _aggressionProgressText.text = $"{_aggressionController.AggressionValue} / 100";
            _aggressionProgressBar.value = _aggressionController.NormalizedAggressionValue;
        }

        private void Awake()
        {
            _aggressionController = Find.AIAgressionController;
        }

    }
}