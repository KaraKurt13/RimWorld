using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Room
    {
        public Engine Engine;

        public List<Tile> Tiles = new();

        public List<Tile> Boundaries = new();

        public List<Chunk> Chunks = new();

        public void UpdateDueToTileChange(Tile tile)
        {
            // If wall placed
            if (tile.Object == null)
            {
                var undefinedTiles = new HashSet<Tile>();
                var tileToCheck = tile;
                var queue = new Queue<Tile>();
                queue.Enqueue(tileToCheck);

                // Cicle for random chunk, that must be checked for being connected with
                while (queue.Count() > 0)
                {
                    Debug.Log("!");
                    Tile currentTile = queue.Dequeue();
                    undefinedTiles.Add(currentTile);
                    var neighbours = currentTile.GetNeighbours()
                        .Where(t => (t.Object == null || (t.Object is Building building && !building.BuildingType.IsRoomBoundary)) 
                        && !undefinedTiles.Contains(t) && !queue.Contains(t));
                    if (neighbours.Any(t => t.IsBoundary || t.RelatedRooms.Count == 0))
                    {
                        Destroy();
                        return;
                    }

                    foreach (var neighbour in neighbours)
                    {
                        queue.Enqueue(neighbour);
                    }
                }
                Engine.CurrentWorld.MergeTilesIntoRoom(undefinedTiles.ToList());
            }

            // If wall removed

        }

        public void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.RelatedRooms.Remove(this);
            }

            foreach (var tile in Boundaries)
            {
                tile.RelatedRooms.Remove(this);
            }
        }
    }
}