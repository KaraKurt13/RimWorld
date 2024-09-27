using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Craft
{
    public class ItemRequirement
    {
        public ItemTypeEnum Item;

        public int Amount;

        public bool RequirementFulfilled(IEnumerable<ItemsContainer> containers)
        {
            return true;
        }
    }
}