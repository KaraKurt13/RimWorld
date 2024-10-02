using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Objects
{
    public class Plant : Thing
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Plant;

        public override int Width => 1;

        public override int Height => 1;

        public PlantType PlantType;

        public PlantGrowthStage GrowthStage;

        public int CurrentGrowthTick;

        private int _stage2GrowthTick;

        private bool _isGrowing = false, _isOxygenSatisfied = true;

        private float _oxygenConsumingValue = 0.1f;

        public void StartGrowing()
        {
            CurrentGrowthTick = 0;
            _stage2GrowthTick = PlantType.GrowthTimeInTicks / 2;
            SetGrowthStage(PlantGrowthStage.Seedling);
            _isGrowing = true;
        }

        private void Update()
        {
            if (_isGrowing)
                GrowthTick();
        }

        public void GrowthTick()
        {
            if (!CanGrow())
            {
                WitherTick();
                return;
            }
            CurrentGrowthTick++;
            if (CurrentGrowthTick == _stage2GrowthTick)
            {
                SetGrowthStage(PlantGrowthStage.GrowingSprout);
            }
            if (CurrentGrowthTick == PlantType.GrowthTimeInTicks)
            {
                _isGrowing = false;
                SetGrowthStage(PlantGrowthStage.MaturePlant);
            }
        }

        private float _durablityLossPerTick = 0.1f;

        private void WitherTick()
        {
            Durability -= _durablityLossPerTick;
            if (Durability <= 0)
            {
                Destroy();
            }
        }

        public void SetGrowthStage(PlantGrowthStage stage)
        {
            GrowthStage = stage;
            switch (stage)
            {
                case PlantGrowthStage.Seedling:
                    Renderer.sprite = PlantType.Stage1;
                    break;
                case PlantGrowthStage.GrowingSprout:
                    Renderer.sprite = PlantType.Stage2;
                    break;
                case PlantGrowthStage.MaturePlant:
                    Renderer.sprite = PlantType.Stage2;
                    break;
            }
        }

        public bool CanGrow()
        {
            if (!_isOxygenSatisfied) return false;
            var tile = Tiles.Single();
            var hydroponics = tile.Thing.Property as Hydroponics;
            
            
            
            return true;
        }

        public void ConsumeOxygen()
        {
            var tile = Tiles.Single();
            if (tile.OxygenValue < 0.1f)
            {
                _isOxygenSatisfied = false;
                return;
            }

            tile.DecreaseOxygen(_oxygenConsumingValue);
            _isOxygenSatisfied = true;
        }

        private void Start()
        {
            Renderer = GetComponent<SpriteRenderer>();
            Durability = 100f;
        }
    }
}