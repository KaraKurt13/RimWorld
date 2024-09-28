using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public abstract class ItemUsageBase
    {
        public abstract ItemUsageTypeEnum UsageType { get; }

        public abstract void Use();

        public abstract bool CanBeUsed();

        public bool DestroyOnUse;

        public bool TryUse()
        {
            if (CanBeUsed())
            {
                Use();
                return true;
            }

            return false;
        }
    }
}