using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using System;

public class World : MonoBehaviour
{
    public Engine Engine;

    public Tile[,] Tiles;

    public Tilemap Ground, Floor, Walls, Roof;

    public Tilemap PrefabTilemap;

    public List<Structure> Structures = new List<Structure>();

    private int _widthOffset, _heightOffset;

    /// <summary>
    /// Returns tile of certain cell coordinates
    /// </summary>
    /// <param name="x">X cell cordinate</param>
    /// <param name="y">Y cell coordinate</param>
    /// <returns></returns>
    public Tile GetTile(int x, int y)
    {
        return Tiles[x+_widthOffset,y+_heightOffset];
    }

    /// <summary>
    /// Return tile of certain world position
    /// </summary>
    /// <param name="position">World position</param>
    /// <returns></returns>
    public Tile GetTile(Vector2 position)
    {
        var tilePos = Ground.WorldToCell(position);
        return Tiles[tilePos.x + _widthOffset, tilePos.y + _heightOffset];
    }

    public void InitTerrain()
    {
        Tiles = new Tile[100, 100];
        _widthOffset = 100 / 2;
        _heightOffset = 100 / 2;
        for(int i = 0; i < 100; i++)
        {
            for(int j = 0; j < 100; j++)
            {
                var tile = new Tile();
                var randomGround = Engine.TileSprites.GetRandom();
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                tile.X = x;
                tile.Y = y;
                tile.GroundType = GrountTypeEnum.Dirt;
                tile.Center = Ground.GetCellCenterWorld(new Vector3Int(x, y));
                Tiles[i, j] = tile;
                Ground.SetTile(new Vector3Int(x,y,0), randomGround);
            }
        }
        CreateStructure();
    }

    public void CreateStructure() //add Vector3 or tile position for creation
    {
        var structure = new Structure();
        var prefab = Engine.Resources.StructurePrefabs.Structures[0]; //Get random prefab
        // Setting walls
        var wallTilemap = prefab.StructureTilemap.Walls;
        wallTilemap.cellBounds.position.Set(0,0,0);
        foreach (var bound in wallTilemap.cellBounds.allPositionsWithin)
        {
            if(wallTilemap.HasTile(bound)) 
            {
                var tile = GetTile(bound.x, bound.y);
                var tileBase = wallTilemap.GetTile(bound);
                var wallEnum = (BuildingTypeEnum) Enum.Parse(typeof(BuildingTypeEnum), tileBase.name);
                var wallObject = Instantiate(Engine.Resources.BuildingPrefabs.Wall, tile.Center, Quaternion.identity).GetComponent<Wall>();
                wallObject.Center = tile.Center;
                wallObject.BuildingType = Engine.BuildingTypes[wallEnum];
                tile.Object = wallObject;
                Walls.SetTile(bound, tileBase);
                structure.ObjectTiles.Add(tile);
            }
        }

        // Setting floor
        var floorTilemap = prefab.StructureTilemap.Floor;
        floorTilemap.cellBounds.position.Set(0, 0, 0);
        foreach(var bound in floorTilemap.cellBounds.allPositionsWithin)
        {
            if(floorTilemap.HasTile(bound))
            {
                var tile = GetTile(bound.x, bound.y);
                var tileBase = floorTilemap.GetTile(bound);
                tile.FloorType = FloorTypeEnum.Metal;
                Floor.SetTile(bound, tileBase);
                structure.FloorTiles.Add(tile);

            }
        }

        //Settings objects
        var objectsTilemap = prefab.StructureTilemap.Objects;
        objectsTilemap.cellBounds.position.Set(0, 0, 0);
        foreach(var bound in objectsTilemap.cellBounds.allPositionsWithin)
        {
            if(objectsTilemap.HasTile(bound))
            {
                var tile = GetTile(bound.x, bound.y);
                var objectType = (BuildingTypeEnum)Enum.Parse(typeof(BuildingTypeEnum), objectsTilemap.GetTile(bound).name);
                Engine.CreateBuilding(tile.X, tile.Y, objectType);
            }
        }

        structure.Name = prefab.Name;
        structure.Type = prefab.Type;
        Structures.Add(structure);
    }

    public void UpdateTileTexture()
    {

    }
}
