using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class HydroponicSlot
    {
        public Tile Tile { get; }

        public Plant Plant { get; set; }

        public HydroponicSlot(Tile tile)
        {
            Tile = tile;
        }

        public void PlantSeed(ItemTypeEnum seed) 
        {
            var plantType = DataLibrary.SeedToPlant[seed];
            var plant = Find.Engine.CreatePlant(Tile, plantType);
            Plant = plant;
        }

        public bool TryCollectPlant()
        {
            var player = Find.Player;
            foreach (var item in Plant.SpecificType.Drop)
            {
                var drop = item.GetItemDrop();
                if (drop.Value == 0) continue;

                var tile = Find.Player.CurrentTile;
                if (player.Inventory.ItemCanBeAdded(drop.Key, drop.Value))
                {
                    player.Inventory.Add(drop.Key, drop.Value);
                }
                else
                {
                    // just drop
                }
            }
            Plant.Destroy();
            Plant = null;
            return true;
        }
    }
}