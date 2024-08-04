using Assets.Scripts.Main.SaveData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class ItemsContainerSaveData
    {
        public Dictionary<ItemTypeEnum, int> Container = new();

        public int Size;
    }

}