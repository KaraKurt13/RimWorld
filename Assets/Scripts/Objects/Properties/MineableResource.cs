using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class MineableResource : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.MineableResource;

        public int RequiredMiningLevel;

        public List<ItemDrop> ItemDrop { get; }

        public MineableResource(List<ItemDrop> itemDrop, int requiredLevel)
        {
            ItemDrop = itemDrop;
            RequiredMiningLevel = requiredLevel;
        }
    }
}