using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class OxygenSystem
    {
        public Engine Engine;

        public List<Thing> OxygenProducers = new();

        private float _timeTillTick;

        private static float _basicTimeForTick = 0.5f;

        public OxygenSystem(Engine engine)
        {
            Engine = engine;
            _timeTillTick = _basicTimeForTick;
        }

        public void Tick()
        {
            _timeTillTick -= Time.deltaTime;
            if (_timeTillTick > 0) return;
            
            foreach (var room in Engine.Rooms)
            {
                var tiles = room.GetSpaceTiles()
                    .Union(room.GetBoundaryTiles()
                    .Where(t => t.GetOxygenConductivityValue() > 0))
                    .OrderByDescending(t => t.OxygenValue);
                foreach (var tile in tiles)
                {
                    tile.OxygenTick();
                }
            }

            ProduceOxygen();
            Engine.Player.Stats.OxygenTick();
            foreach (var plant in Engine.Plants)
            {
                plant.ConsumeOxygen();
            }
            _timeTillTick = _basicTimeForTick;
        }

        private void ProduceOxygen()
        {
            foreach (var building in OxygenProducers)
            {
                if (building.Tiles.Any(t => t.RelatedRoom == null)) return;
                var property = building.Property as OxygenProducer;
                if (!property.IsPowered || !property.IsOn) continue;
                var produceValue = property.CurrentProduceValue;
                var tiles = building.Tiles;

                foreach (var tile in tiles)
                {
                    tile.IncreaseOxygen(produceValue);
                }
            }
        }
    }
}