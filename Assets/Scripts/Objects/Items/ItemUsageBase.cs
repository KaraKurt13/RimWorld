using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public abstract class ItemUsageBase
    {
        public abstract ItemUsageTypeEnum UsageType { get; }

        public int RequiredAmountToUse { get; set; } = 1;

        public abstract void Use(ItemsContainer container, ItemThing item);

        public abstract bool CanBeUsed();

        public bool DestroyOnUse;

        public bool TryUse(ItemsContainer container, ItemThing item)
        {
            if (CanBeUsed())
            {
                Use(container, item);
                return true;
            }

            return false;
        }
    }
}