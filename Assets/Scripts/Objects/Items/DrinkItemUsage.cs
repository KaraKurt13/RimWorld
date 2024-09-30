using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class DrinkItemUsage : ItemUsageBase
    {
        public float ThirstSatisfaction;

        public override ItemUsageTypeEnum UsageType => ItemUsageTypeEnum.Drink;

        public override bool CanBeUsed()
        {
            return true;
        }

        public override void Use(ItemsContainer container, ItemThing item)
        {
            Find.Player.Stats.Hydration += ThirstSatisfaction;
        }
    }
}