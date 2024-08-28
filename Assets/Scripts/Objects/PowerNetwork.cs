using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class PowerNetwork
    {
        public Engine Engine;

        public List<Wire> Wires = new();

        public List<PowerGenerator> PowerGenerators = new();

        public List<PowerContainer> PowerContainers = new();

        public List<IPowerConsumer> PowerConsumers = new();

        public void Tick()
        {
            var totalGeneration = PowerGenerators.Sum(g => g.GenerationTick());
 
            foreach (var consumer in PowerConsumers)
            {
                consumer.TryConsume(ref totalGeneration);
                Debug.Log(consumer.IsPowered);

            }

            if (PowerContainers.Count == 0) return;

            var containersToFill = PowerContainers.Count(c => !c.IsFull()); 

            if (containersToFill != 0 && totalGeneration != 0)
            {
                DistributePowerBetweenContainers(totalGeneration);
            }

            foreach (var consumer in PowerConsumers.Where(c => !c.IsPowered))
            {
                var requiredPower = consumer.RequiredPower;
                if (PowerContainers.Sum(c => c.CurrentCharge) < requiredPower) continue;
                PowerUpConsumerFromContainers(consumer);
            }

        }

        private void DistributePowerBetweenContainers(float totalPower)
        {
            var containersToFill = PowerContainers.Where(c => !c.IsFull());
            var containersAmount = containersToFill.Count();
            if (containersAmount == 0) return;

            var powerPerContainer = totalPower / containersAmount;
            foreach (var container in containersToFill)
            {
                float powerToAdd = Mathf.Min(powerPerContainer, container.MaxCapacity - container.CurrentCharge);
                container.AddPower(powerToAdd);
                totalPower -= powerToAdd;
            }

            if (totalPower > 0)
            {
                DistributePowerBetweenContainers(totalPower);
            }
        }

        private void PowerUpConsumerFromContainers(IPowerConsumer consumer)
        {
            var requiredValue = consumer.GetConsumptionPerTick();
            var powerContainers = PowerContainers.Where(c => c.CurrentCharge > 0);
            var totalAvailableCharge = PowerContainers.Sum(c => c.CurrentCharge);
            foreach (var container in powerContainers)
            {
                var share = (container.CurrentCharge / totalAvailableCharge) * requiredValue;
                var chargeToConsume = Mathf.Min(share, container.CurrentCharge);
                container.RemovePower(chargeToConsume);
            }

            consumer.TryConsume(ref requiredValue);
        }

        public bool RequiresPowerGeneration()
        {
            if (PowerContainers.Count(c => !c.IsFull()) > 0) return true;
            if (PowerConsumers.Count > 0) return true; // maybe add check for functionality later
            return false;
        }

        public void AddWire(Wire wire)
        {
            Wires.Add(wire);
            wire.RelatedNetwork = this;
        }

        public void RemoveWire(Wire wire)
        {
            Wires.Remove(wire);
            if (Wires.Count == 0) Destroy();
        }

        public void Destroy()
        {
            Engine.PowerNetworks.Remove(this);
            Wires.Clear();
            PowerGenerators.Clear();
            PowerConsumers.Clear();
        }

        public PowerNetwork(Engine engine, IEnumerable<Wire> wires)
        {
            Engine = engine;
            Engine.PowerNetworks.Add(this);
            foreach (var wire in wires) AddWire(wire);
            var tiles = wires.SelectMany(w => w.Tiles);
            PowerGenerators.AddRange(
                tiles
                .Select(t => t.Thing?.Property)
                .OfType<PowerGenerator>()
                .Distinct());

            PowerContainers.AddRange(
                tiles
                .Select(t => t.Thing?.Property)
                .OfType<PowerContainer>()
                .Distinct());

            PowerConsumers.AddRange(
                tiles
                .Select(t => t.Thing?.Property)
                .OfType<IPowerConsumer>()
                .Distinct());
        }

        public float GetMaxCapacity()
        {
            if (PowerContainers.Count == 0) return 0;
            return PowerContainers.Sum(c => c.MaxCapacity);
        }

        public float GetCurrentCharge()
        {
            if (PowerContainers.Count == 0) return 0;
            return PowerContainers.Sum(c => c.CurrentCharge);
        }

        public float GetPowerUsagePerSecond()
        {
            if (PowerConsumers.Count == 0) return 0;
            return PowerConsumers.Sum(c => c.RequiredPower);
        }

        public float GetPowerGenerationPerSecond()
        {
            if (PowerGenerators.Count == 0) return 0;
            return PowerGenerators.Sum(g => g.GetCurrentGenerationPerSecond());
        }
    }
}