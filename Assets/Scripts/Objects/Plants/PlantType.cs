using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class PlantType
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public PlantTypeEnum Type { get; set; }

        public int GrowthTimeInSeconds { get; set; }

        public int GrowthTimeInTicks { get => GrowthTimeInSeconds * TimeController.TicksPerSecond; }

        public int MinTemperature { get; set; }

        public int MaxTemperature { get; set; }

        public List<ItemDrop> Drop { get; set; } = new();

        public Sprite Stage1, Stage2, Stage3;
    }
}