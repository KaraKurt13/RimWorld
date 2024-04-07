using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public abstract class ObjectSaveData
    {
        public List<TileSaveData> Tiles = new();

        public abstract ObjectTypeEnum ObjectType { get; }
    }
}


