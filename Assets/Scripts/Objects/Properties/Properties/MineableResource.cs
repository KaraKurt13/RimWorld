using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class MineableResource : Property
    {
        public override PropertyEnum Type => PropertyEnum.MineableResource;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Resource;

        public int RequiredMiningLevel { get; private set; }

        public List<ItemDrop> ItemDrops { get; private set; }

        public MineableResource(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}