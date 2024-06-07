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

                while (queue.Count() > 0)
                {
                    Tile currentTile = queue.Dequeue();
                    undefinedTiles.Add(currentTile);
                    var neighbours = currentTile.GetAllNeighbours()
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
                return;
            }
            else
            {
                if (tile.Object is Building building && building.BuildingType.IsRoomBoundary)
                {
                    Debug.Log(TilemapHelper.GetConnectedWalls(tile).Count());
                    
                }
            }
        }

        public void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.RelatedRooms.Remove(this);
            }
        }

        public IEnumerable<Tile> GetBoundaryTiles()
        {
            return Tiles.Where(t => t.Object != null 
            && t.Object is Building building 
            && building.BuildingType.IsRoomBoundary);
        }

        public void CheckIfRoomStillExists()
        {
            if (!RoomStillExists()) Destroy();
        }

        private bool RoomStillExists()
        {
            if (Tiles.Count == 0) return false;
            return true;
        }

        public void UpdateRoom()
        {

        }
    }
}