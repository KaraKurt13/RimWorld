using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public interface IPowerConsumer
    {
        public float RequiredPower { get; }

        public bool IsPowered { get; protected set; }

        public void TryConsume(ref float incommingPower)
        {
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