using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class PlantType : MonoBehaviour
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public ItemTypeEnum Type { get; set; }

        public int GrowthTimeInSeconds { get; set; }

        public int GrowthTimeInTicks { get => GrowthTimeInSeconds * TimeController.TicksPerSecond; }

        public List<ItemDrop> Drop { get; set; } = new();
    }
}