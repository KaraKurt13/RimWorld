using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public abstract class ThingGenerationData
    {
        public TileGenerationData InitTile;

        public List<TileGenerationData> Tiles;

        public ThingOrientation Orientation;

        public abstract ThingCategoryEnum ObjectCategory { get; }
    }
}