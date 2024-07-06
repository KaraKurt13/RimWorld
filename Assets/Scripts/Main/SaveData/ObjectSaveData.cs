using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public abstract class ObjectSaveData
    {
        public TileSaveData InitTile;

        public List<TileSaveData> Tiles;

        public ThingOrientation Orientation;

        public abstract ThingCategoryEnum ObjectCategory { get; }
    }
}


