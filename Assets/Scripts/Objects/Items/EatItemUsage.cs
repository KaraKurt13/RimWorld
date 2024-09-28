using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class EatItemUsage : ItemUsageBase
    {
        public float HungerSatisfaction;

        public override ItemUsageTypeEnum UsageType => ItemUsageTypeEnum.Eat;

        public override bool CanBeUsed()
        {
            return true;
        }

        public override void Use()
        {
            Find.Player.Stats.Satiation += HungerSatisfaction;
        }
    }
}