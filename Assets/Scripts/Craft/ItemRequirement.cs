using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Craft
{
    public class ItemRequirement
    {
        public ItemTypeEnum Item;

        public int Amount;

        public bool RequirementFulfilled()
        {
            return true;
        }
    }
}