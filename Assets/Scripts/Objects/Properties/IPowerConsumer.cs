using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public interface IPowerConsumer
    {
        public abstract float RequiredPower { get; set; }

        public bool IsPowered { get; set; }

        public void TryConsume(ref float incommingPower)
        {
            Debug.Log($"Consuming {incommingPower}V with required {RequiredPower}V");
            if (incommingPower - RequiredPower > 0)
            {
                incommingPower -= RequiredPower;
                IsPowered = true;
                return;
            }
            IsPowered = false;
        }
    }
}