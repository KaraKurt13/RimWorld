using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class Plant : Thing
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Plant;

        public override int Width => 1;

        public override int Height => 1;

        public PlantType PlantType;

        public Sprite Stage1, Stage2, Stage3;

        public PlantGrowthStage GrowthStage;

        public int CurrentGrowthTick;

        public void StartGrowing()
        {
            CurrentGrowthTick = PlantType.GrowthTimeInTicks;
            SetGrowthStage(PlantGrowthStage.Seedling);
        }

        public void GrowthTick()
        {

        }

        public void SetGrowthStage(PlantGrowthStage stage)
        {
            GrowthStage = stage;
            switch (stage)
            {
                case PlantGrowthStage.Seedling:
                    Renderer.sprite = Stage1;
                    break;
                case PlantGrowthStage.GrowingSprout:
                    Renderer.sprite = Stage2;
                    break;
                case PlantGrowthStage.MaturePlant:
                    Renderer.sprite = Stage2;
                    break;
            }
        }
    }
}