using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class EatItemUsage : ItemUsageBase
    {
        public float HungerSatisfaction { get; set; }

        public override ItemUsageTypeEnum UsageType => ItemUsageTypeEnum.Eat;

        public override bool CanBeUsed()
        {
            return true;
        }

        // Maybe later add to container owner type (Player : Unit / Drone : Unit) and instead of player use it on container owner
        public override void Use(ItemsContainer container, ItemThing item)
        {
            Find.Player.Stats.Satiation += HungerSatisfaction;
            container.Remove(item.Type.Type, RequiredAmountToUse);
        }
    }
}