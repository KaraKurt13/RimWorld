using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using static UnityEngine.RuleTile.TilingRuleOutput;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Main;

public class Tile
{
    public WorldTile WorldTile;

    public Chunk Chunk;

    public Object Object;

    public OrderObject RelatedOrder;

    public Room RelatedRoom;

    public float OxygenValue = 0;

    public List<Tile> Neighbours;

    public List<Tile> OrthogonalNeighbours;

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

    public void InitNeighbours()
    {
        Neighbours = new();
        int[] rowOffsets = { -1, 1, 0, 0, -1, -1, 1, 1 };
        int[] colOffsets = { 0, 0, -1, 1, -1, 1, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = X + rowOffsets[i];
            int newCol = Y + colOffsets[i];
            var neighbour = WorldTile.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                Neighbours.Add(neighbour);
            }
        }

        OrthogonalNeighbours = new();
        int[] rowOffsetsOrt = { -1, 1, 0, 0 };
        int[] colOffsetsOrt = { 0, 0, -1, 1 };
        for (int i = 0; i < rowOffsetsOrt.Length; i++)
        {
            int newRow = X + rowOffsetsOrt[i];
            int newCol = Y + colOffsetsOrt[i];
            var neighbour = WorldTile.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                OrthogonalNeighbours.Add(neighbour);
            }
        }
    }

    public IEnumerable<Tile> GetAllNeighbours()
    {
        return Neighbours;
    }

    public IEnumerable<Tile> GetOrthogonalNeighbours()
    {
        return OrthogonalNeighbours;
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
        var relatedRooms = GetRelatedRooms();
        if (relatedRooms.Count() != 0)
        {
            foreach (var room in relatedRooms)
            {
                room.UpdateDueToTileChange(this);
            }
            return;
        }

        if (GetAllNeighbours().Any(n => n.HasRoomBoundaryObject()))
        {
            var walls = TilemapHelper.GetConnectedWalls(this);
            TilemapHelper.CreateRoomIfPossible(walls);
        }
    }

    public bool HasRoomBoundaryObject()
    {
        if (Object != null && Object is Building building && building.BuildingType.IsRoomBoundary) return true;
        return false;
    }

    public IEnumerable<Room> GetRelatedRooms()
    {
        var rooms = GetAllNeighbours().Where(n => n.RelatedRoom != null).Select(n => n.RelatedRoom).ToList();
        if (RelatedRoom != null) rooms.Add(RelatedRoom);
        return rooms.Distinct();
    }

    public IEnumerable<Room> GetOrthogonalRelatedRooms()
    {
        var rooms = GetOrthogonalNeighbours().Where(n => n.RelatedRoom != null).Select(n => n.RelatedRoom).ToList();
        if (RelatedRoom != null) rooms.Add(RelatedRoom);
        return rooms.Distinct();
    }

    #region Oxygen
    public void IncreaseOxygen(float value)
    {
        var increasedOxygen = OxygenValue + value;
        if (increasedOxygen > 1)
        {
            OxygenValue = 1;
            var diff = increasedOxygen - 1;
            var tiles = GetOxygenConductiveTiles().Where(t => t.OxygenValue < OxygenValue);
            var increaseValue = diff / tiles.Count();
            
            foreach (var tile in tiles)
            {
                tile.IncreaseOxygen(increaseValue);
            }
            return;
        }
        OxygenValue = Mathf.Clamp(OxygenValue + value, 0, 1);
    }

    public void DecreaseOxygen(float value)
    {
        OxygenValue = Mathf.Clamp(OxygenValue - value, 0, 1);
    }

    public void OxygenTick()
    {
        DecreaseOxygen(GetOxygenPenalties());

        if (OxygenValue == 0) return;
        var tiles = GetOxygenConductiveTiles().Where(t => t.OxygenValue < OxygenValue && t.OxygenValue != 1);
        if (tiles.Count() == 0) return;
        float totalDifference = 0;
        foreach (var neighbor in tiles)
        {
            if (neighbor.OxygenValue < OxygenValue && neighbor.OxygenValue != 1)
            {
                totalDifference += (OxygenValue - neighbor.OxygenValue);
            }
            totalDifference += (OxygenValue - neighbor.OxygenValue);
        }

        var distributionValue = OxygenValue / (tiles.Count() + 1);

        foreach (var tile in tiles)
        {
            tile.IncreaseOxygen(distributionValue);
            DecreaseOxygen(distributionValue);
        }
        
    }

    public bool IsOxygenProductive()
    {
        if (Object != null && Object.Properties.ContainsKey(PropertyTypeEnum.Door))
        {
            var prop = Object.Properties[PropertyTypeEnum.Door] as Door;
            if (prop.IsOxygenConductive) return true;
        }
        return !HasRoomBoundaryObject();
    }

    private IEnumerable<Tile> GetOxygenConductiveTiles()
    {
        foreach (var neighbour in GetAllNeighbours())
        {
            if (neighbour.IsOxygenProductive()) yield return neighbour;
        }
    }

    private float GetOxygenPenalties()
    {
        float total = 0;
        if (Object != null && Object.Properties.ContainsKey(PropertyTypeEnum.Door) && GetOrthogonalNeighbours().Any(t => !t.HasRoomBoundaryObject() && t.RelatedRoom == null))
        {
            var prop = Object.Properties[PropertyTypeEnum.Door] as Door;
            total += prop.IsLocked ? 0.2f : 0.8f;
        }

        return total;
    }
    #endregion Oxygen
}
