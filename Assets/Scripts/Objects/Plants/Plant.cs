using Assets.Scripts.Objects.Infrastructure;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Objects
{
    public class Plant : TypedThing<PlantType>
    {
        public Hydroponics RelatedHydroponics;

        public PlantGrowthStage GrowthStage { get; private set; }

        public PlantStatus WitherStatus { get; private set; }

        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Plant;

        public int CurrentGrowthTick;

        private int _stage2GrowthTick;

        private bool _isGrowing = false, _isOxygenSatisfied = true;

        private float _oxygenConsumingValue = 0.1f;

        public void StartGrowing()
        {
            CurrentGrowthTick = 0;
            _stage2GrowthTick = SpecificType.GrowthTimeInTicks / 2;
            SetGrowthStage(PlantGrowthStage.Seedling);
            _isGrowing = true;
        }

        private void FixedUpdate()
        {
            if (_isGrowing)
                GrowthTick();
        }

        public void GrowthTick()
        {
            UpdateStatus();
            if (WitherStatus != PlantStatus.None)
            {
                WitherTick();
                return;
            }

            CurrentGrowthTick++;
            if (CurrentGrowthTick == _stage2GrowthTick)
            {
                SetGrowthStage(PlantGrowthStage.GrowingSprout);
            }
            if (CurrentGrowthTick == SpecificType.GrowthTimeInTicks)
            {
                _isGrowing = false;
                SetGrowthStage(PlantGrowthStage.MaturePlant);
            }
        }

        private float _durablityLossPerTick = 0.1f;

        private void UpdateStatus()
        {
            if (!_isOxygenSatisfied)
            {
                WitherStatus = PlantStatus.OxygenDeficit;
                return;
            }

            var tile = Tiles.Single();
            var hydroponics = tile.Building.Property as Hydroponics;

            if (!hydroponics.IsPowered)
            {
                WitherStatus = PlantStatus.NoPoweredHydroponics;
                return;
            }

            if (tile.Temperature > SpecificType.MaxTemperature || tile.Temperature < SpecificType.MinTemperature)
            {
                WitherStatus = PlantStatus.WrongTemperature;
                return;
            }

            WitherStatus = PlantStatus.None;
        }

        private void WitherTick()
        {
            Durability -= _durablityLossPerTick;
            if (Durability <= 0)
            {
                //Destroy();
            }
        }

        public void SetGrowthStage(PlantGrowthStage stage)
        {
            GrowthStage = stage;
            Renderer.sprite = GetActualSprite();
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

        public Sprite GetActualSprite()
        {
            switch (GrowthStage)
            {
                case PlantGrowthStage.Seedling:
                    return SpecificType.Stage1;
                case PlantGrowthStage.GrowingSprout:
                    return SpecificType.Stage2;
                case PlantGrowthStage.MaturePlant:
                    return SpecificType.Stage3;
            }

            return null;
        }

        private void Start()
        {
            Renderer = GetComponent<SpriteRenderer>();
            Durability = 100f;
        }

        /* public override void Destroy()
         {
             Engine.Plants.Remove(this);
             Destroy(this.gameObject);
         }*/
    }
}