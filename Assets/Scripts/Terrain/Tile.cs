using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;

public class Tile
{
    public WorldTile WorldTile;

    public Chunk Chunk;

    public Object Object;

    public List<Room> RelatedRooms = new();

    public bool IsBoundary = false;

    public FloorTypeEnum FloorType;

    public GroundTypeEnum GroundType;

    public RoofTypeEnum RoofType;

    public TileVisibility Visibility;

    public int X, Y;

    public Vector2 Center;

    public bool HasObject() // Later add check for objects 
    {
        if (Object != null)
        {
            return true;
        }

        return false;
    }

    public bool HasFloor()
    {
        if(FloorType != FloorTypeEnum.None)
        {
            return true;
        }

        return false;
    }

    public IEnumerable<Tile> GetAllNeighbours()
    {
        int[] rowOffsets = { -1, 1, 0, 0, -1, -1, 1, 1 };
        int[] colOffsets = { 0, 0, -1, 1, -1, 1, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = X + rowOffsets[i];
            int newCol = Y + colOffsets[i];
            var neighbour = WorldTile.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                yield return neighbour; 
            }
        }
    }

    public IEnumerable<Tile> GetOrthogonalNeighbours()
    {
        int[] rowOffsets = { -1, 1, 0, 0 };
        int[] colOffsets = { 0, 0, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = X + rowOffsets[i];
            int newCol = Y + colOffsets[i];
            var neighbour = WorldTile.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                yield return neighbour;
            }
        }
    }

    public Tile GetClosestEmptyTile()
    {
        var neighbours = GetAllNeighbours().Where(t => t.Object == null);
        var tileFound = false;
        var previousTiles = new List<Tile>();
        var newTiles = new List<Tile>();
        while (!tileFound)
        {
            if (neighbours.Count() == 0)
            {
                // check for any tile in radius
            }

            foreach (var tile in neighbours)
            {
                if (tile.Object == null)
                {
                    return tile;
                }
                previousTiles.Add(tile);
            }

            
            foreach (var tile in neighbours)
            {
                newTiles.AddRange(tile.GetAllNeighbours().Except(neighbours));
            }
            neighbours = newTiles;
            newTiles.Clear();
        }

        return null;
    }

    public void UpdateVisibility()
    {
        switch (Visibility)
        {
            case TileVisibility.Visible:
                {
                    if (Object != null && Object.Renderer != null)
                    {
                        Object.Renderer.enabled = true;
                    }

                    break;
                }
            case TileVisibility.Fog:
                {
                    if (Object != null && Object.Renderer != null)
                    {
                        if (Object.Tiles.Any(t => t.Visibility == TileVisibility.Visible))
                        {
                            Object.Renderer.enabled = true;
                            break;
                        }

                        Object.Renderer.enabled = false;
                    }

                    break;
                }
        }
        
    }

    public void UpdateTileDueToObject()
    {
        if (Object == null)
        {
            if (RelatedRooms.Count != 0)
            {
                foreach (var room in RelatedRooms)
                {
                    room.CheckIfRoomStillExists();
                }
            }
        }

        if (Object is Building building && building.BuildingType.IsRoomBoundary)
        {
            if (RelatedRooms.Count != 0)
            {
                foreach (var room in RelatedRooms)
                {
                    room.UpdateRoom();
                }
                return;
            }

            var walls = TilemapHelper.GetConnectedWalls(this);
            var rooms = walls.SelectMany(w => RelatedRooms).Distinct();
            if (rooms.Count() != 0)
            {
                foreach (var room in rooms)
                {
                    room.UpdateDueToTileChange(this);
                }    
            }
            TilemapHelper.CreateRoomIfPossible(walls);
        }
    }
}
