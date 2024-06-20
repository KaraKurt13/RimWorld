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
            if (tile.Object == null)
            {
                UpdateRoomDueToWallDestruction(tile);
                return;
            }

            if (tile.HasRoomBoundaryObject())
            {
                UpdateRoomDueToWallConstruction(tile);
            }
        }

        private void UpdateRoomDueToWallDestruction(Tile tile)
        {
            var orthogonalNeighbours = tile.GetOrthogonalNeighbours();
            if (orthogonalNeighbours.Any(t => t.RelatedRoom == this))
            {
                Tiles.Add(tile);
                tile.RelatedRoom = this;
            }

            var rooms = tile.GetOrthogonalRelatedRooms();
            if (rooms.Count() > 1)
            {
                TilemapHelper.MergeRooms(rooms);
                return;
            }

            if (!RoomStillExists()) 
            { 
                Destroy();
                return;
            }

        }

        private void UpdateRoomDueToWallConstruction(Tile tile)
        {
            if (Tiles.Contains(tile))
            {
                Tiles.Remove(tile);
                tile.RelatedRoom = null;
            }
            if (!RoomStillExists())
            {
                Destroy();
                return;
            }

            var unchekedTiles = GetSpaceTiles().ToList();
            var roomIsDivided = false;

            while (unchekedTiles.Count() != 0)
            {
                var roomTiles = TilemapHelper.GetEnclosedTiles(unchekedTiles.First()).ToList();
                unchekedTiles = unchekedTiles.Except(roomTiles).ToList();

                if (unchekedTiles.Count != 0) roomIsDivided = true;
                if (roomIsDivided) TilemapHelper.CreateRoom(roomTiles);
            }

            if (roomIsDivided)
            {
                Debug.Log("Room is divided");
                Destroy();
            }
        }

        public void Destroy()
        {
            foreach (var tile in GetBoundaryTiles().Where(t => t.IsOxygenProductive() && t.GetOrthogonalNeighbours().All(t => t.RelatedRoom == null)))
            {
                tile.OxygenValue = 0;
            }

            foreach (var tile in Tiles)
            {
                tile.OxygenValue = 0; // later add degradation method to slowly decrease oxygen value
                tile.RelatedRoom = null;
            }
            
            Tiles.Clear();
            Engine.Rooms.Remove(this);
        }

        public IEnumerable<Tile> GetBoundaryTiles()
        {
            return Tiles.SelectMany(t => t.GetAllNeighbours()
                .Where(o => !Tiles.Contains(o)))
                .Distinct()
                .ToList();
        }

        public IEnumerable<Tile> GetSpaceTiles()
        {
            return Tiles;
        }

        private bool RoomStillExists()
        {
            if (GetSpaceTiles().Count() == 0) return false;

            if (GetBoundaryTiles().Any(t => !t.HasRoomBoundaryObject())) return false;

            return true;
        }
    }
}