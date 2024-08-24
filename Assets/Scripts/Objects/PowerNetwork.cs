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

        public List<Thing> PowerConsumers = new();

        public void Tick()
        {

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
            PowerGenerators.AddRange(
                wires
                .SelectMany(w => w.Tiles)
                .Select(t => t.Thing?.Property)
                .OfType<PowerGenerator>()
                .Distinct());

            PowerContainers.AddRange(
                wires
                .SelectMany(w => w.Tiles)
                .Select(t => t.Thing?.Property)
                .OfType<PowerContainer>()
                .Distinct());
        }
    }
}