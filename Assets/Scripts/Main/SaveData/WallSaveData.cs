using Assets.Scripts.Main.SaveData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class WallSaveData : BuildingSaveData
    {
        public override ObjectTypeEnum ObjectType => ObjectTypeEnum.Wall;
    }
}