using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ItemThing
    {
        public ItemType Type;

        public int StackCount;

        public int MaxStackCount => Type.MaxStackCount;

        public ItemThing(ItemTypeEnum type)
        {
            Type = DataLibrary.Items[type];
        }
    }
}