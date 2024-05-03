using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public abstract class ObjectSaveData
    {
        public TileSaveData InitTile;

        public List<TileSaveData> Tiles;

        public ObjectOrientationEnum Orientation;

        public abstract ObjectTypeEnum ObjectType { get; }
    }
}


