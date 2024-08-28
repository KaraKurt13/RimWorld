using Assets.Scripts.Main;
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
            var requiredPowerPerTick = GetConsumptionPerTick();
            Debug.Log($"Consuming {incommingPower}V with required {requiredPowerPerTick}V");
            
            if (incommingPower - requiredPowerPerTick > 0)
            {
                incommingPower -= requiredPowerPerTick;
                IsPowered = true;
                return;
            }
            IsPowered = false;
        }

        public float GetConsumptionPerTick()
        {
            return RequiredPower / TimeController.TicksPerSecond;
        }
    }
}