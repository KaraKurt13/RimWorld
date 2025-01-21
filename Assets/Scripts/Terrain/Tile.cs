using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using UnityEngine.Rendering.UI;
using Assets.Scripts.Helpers;
using Assets.Scripts.Objects.Infrastructure;

public class Tile
{
    public WorldTile WorldTile;

    public Chunk Chunk;

    public TypedThing Building;
    public Plant Plant;
    public Wire Wire;

    public PrecipitationType PrecipitationType;
    public float PrecipitationValue = 0;

    public OrderObject RelatedOrder;

    public Room RelatedRoom;

    public float OxygenValue { get; private set; } = 0;

    public int Temperature
    {
        get
        {
            if (RelatedRoom == null)
                return Find.TemperatureSystem.CurrentTemperature;
            else return RelatedRoom.TemperatureZone.CurrentTemperature;
        }
    }

    public List<Tile> Neighbours;

    public List<Tile> OrthogonalNeighbours;

    public bool IsBoundary = false;

    public FloorTypeEnum FloorType;

    public GroundTypeEnum GroundType;

    public RoofTypeEnum RoofType;

    public TileVisibility Visibility { get; private set; }

    public int X { get; }

    public int Y { get; }

    public Vector2 Center { get; }

    public bool HasObject() // Later add check for objects 
    {
        if (Building != null)
        {
            return true;
        }

        return false;
    }

    public bool IsWalkable()
    {
        Debug.Log(Building + " _ " + Building?.Type.IsObstacle);
        return Building != null && !Building.Type.IsObstacle;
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
        var neighbours = GetAllNeighbours().Where(t => t.Building == null);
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
                if (tile.Building == null)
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

    public void SetVisibility(TileVisibility visibility)
    {
        if (Visibility == visibility) return;
        Visibility = visibility;
        UpdateObjectsRendering();
    }

    public void UpdateObjectsRendering()
    {
        switch (Visibility)
        {
            case TileVisibility.Visible:
                {
                    if (Building != null && Building.Renderer != null)
                    {
                        Building.Renderer.enabled = true;
                    }
                    if (Plant != null && Plant.Renderer != null)
                    {
                        Plant.Renderer.enabled = true;
                    }
                    break;
                }
            case TileVisibility.Fog:
                {
                    if (Building != null && Building.Renderer != null)
                    {
                        if (Building.IsVisible())
                        {
                            Building.Renderer.enabled = true;
                            break;
                        }

                        Building.Renderer.enabled = false;
                    }

                    if (Plant != null && Plant.Renderer != null)
                    {
                        if (Plant.IsVisible())
                        {
                            Plant.Renderer.enabled = true;
                            break;
                        }
                        Plant.Renderer.enabled = false;
                    }
                    break;
                }
            case TileVisibility.Undiscovered:
                {
                    if (Building != null && Building.Renderer != null)
                    {
                        if (Building.IsVisible())
                        {
                            Building.Renderer.enabled = true;
                            break;
                        }
                        Building.Renderer.enabled = false;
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

    public void UpdatePowerNetwork()
    {
        var networks = GetOrthogonalNeighbours()
            .Where(n => n.Wire != null)
            .Select(t => t.Wire.RelatedNetwork)
            .Distinct();
        if (Wire == null)
        {
            TilemapHelper.CheckPowerNetworkForSeparation(networks.SingleOrDefault());
            return;
        }
        else
        {
            if (networks.Count() == 0) return;
            TilemapHelper.MergePowerNetworks(networks.Append(Wire.RelatedNetwork));
        }
    }

    public bool HasRoomBoundaryObject()
    {
        if (Building is Building building)
        {
            return building.SpecificType.IsRoomBoundary;
        }
        return false;
    }

    public bool IsPrecipitationAffected()
    {
        return RoofType == RoofTypeEnum.None && Building == null;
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

    public Tile(int x, int y, Vector2 center)
    {
        X = x;
        Y = y;
        Center = center;
    }

    #region Oxygen
    public void IncreaseOxygen(float value)
    {
        var increasedOxygen = OxygenValue + value * GetOxygenConductivityValue();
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

    public void Deoxygenate()
    {
        OxygenValue = 0;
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

    public float GetOxygenConductivityValue()
    {
        if (Building?.ThingCategory == ThingCategoryEnum.Wall) return 0;
        if (Building?.Property is SimpleDoor door)
        {
            return door.IsLocked ? 0.4f : 0.9f; // Return oxygenproductivity value of door
        }
            return 1f;
    }

    private IEnumerable<Tile> GetOxygenConductiveTiles()
    {
        foreach (var neighbour in GetAllNeighbours())
        {
            if (neighbour.GetOxygenConductivityValue() > 0) yield return neighbour;
        }
    }

    private float GetOxygenPenalties()
    {
        float total = 0;
        if (Building != null && Building.Property?.Type == PropertyEnum.SimpleDoor && GetOrthogonalNeighbours().Any(t => !t.HasRoomBoundaryObject() && t.RelatedRoom == null))
        {
            var prop = Building.Property as SimpleDoor;
            total += prop.IsLocked ? 0.2f : 0.8f;
        }

        return total;
    }
    #endregion Oxygen
}
