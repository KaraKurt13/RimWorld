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
    }
}