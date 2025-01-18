using Assets.Scripts.Main;
using Assets.Scripts.Objects.Infrastructure;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class PlantType : IThingType
    {
        #region General
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; } = false;

        public bool IsObstacle { get; set; } = false;

        public bool IsRotatable { get; set; } = false;

        public float MaxDurability { get; set; } = 100f;

        #endregion General

        public PlantTypeEnum Type { get; set; }

        public int GrowthTimeInSeconds { get; set; }

        public int GrowthTimeInTicks { get => GrowthTimeInSeconds * TimeController.TicksPerSecond; }

        public int MinTemperature { get; set; }

        public int MaxTemperature { get; set; }

        public List<ItemDrop> Drop { get; set; } = new();

        public Sprite Stage1, Stage2, Stage3;
    }
}