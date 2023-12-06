using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Engine : MonoBehaviour
{
    public TileSprites TileSprites;

    public Player Player;

    public Resources Resources;

    public Terrain Terrain;

    public WorldTile CurrentWorld;

    public Dictionary<BuildingTypeEnum, BuildingType> BuildingTypes;

    public InterfaceController InterfaceController;

    private void Init()
    {
        Resources.Init();
        World.Init(this);
        CurrentWorld = new WorldTile();
        CurrentWorld.Engine = this;
        CurrentWorld.InitTerrain();
        Player.Init();
        InterfaceController.Init();
    }

    public void Start()
    {
        BuildingTypes = TypeDictionaryConstructor.GetBuildingTypes(this);
        Init();
        CreateDroppedItem(ItemTypeEnum.Stone, 5, CurrentWorld.GetTile(0, 0));
        CreateDroppedItem(ItemTypeEnum.Metal, 5, CurrentWorld.GetTile(0, 1));

    }

    public void CreateBuilding(int x, int y, BuildingTypeEnum type)
    {
        var buildingType = BuildingTypes[type];
        var sizeX = buildingType.Width;
        var sizeY = buildingType.Height;
        var tiles = new List<Tile>();

        for(int i = 0; i < sizeX; i++)
        {
            for(int j = 0; j < sizeY; j++)
            {
                var tile = CurrentWorld.GetTile(x + i, y + j);
                tiles.Add(tile);
            }
        }

        var buildingCenter = new Vector2();

        foreach(var tile in tiles)
        {
            buildingCenter.x += tile.Center.x;
            buildingCenter.y += tile.Center.y;
        }

        buildingCenter = buildingCenter / tiles.Count;
        var building = Instantiate(buildingType.Prefab, buildingCenter, Quaternion.identity).GetComponent<Building>();
        building.Engine = this;
        building.BuildingType = buildingType;
        building.Center = buildingCenter;
        building.Container = buildingType.CreateContainer();
        foreach(var tile in tiles)
        {
            tile.Object = building;
            building.Tiles.Add(tile);
        }
    }

    public void CreateStructure() //add Vector3 or tile position for creation
    {
        var structure = new Structure();
        var prefab = Resources.StructurePrefabs.Structures[0]; //Get random prefab
        // Setting walls
        var wallTilemap = prefab.StructureTilemap.Walls;
        wallTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in wallTilemap.cellBounds.allPositionsWithin)
        {
            if (wallTilemap.HasTile(bound))
            {
                var tile = CurrentWorld.GetTile(bound.x, bound.y);
                var tileBase = wallTilemap.GetTile(bound);
                var wallEnum = (BuildingTypeEnum)Enum.Parse(typeof(BuildingTypeEnum), tileBase.name);
                var wallObject = CreateWall(tile, wallEnum, tileBase);
                structure.ObjectTiles.Add(tile);
            }
        }

        // Setting floor
        var floorTilemap = prefab.StructureTilemap.Floor;
        floorTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (floorTilemap.HasTile(bound))
            {
                var tile = CurrentWorld.GetTile(bound.x, bound.y);
                var tileBase = floorTilemap.GetTile(bound);
                tile.FloorType = FloorTypeEnum.Metal;
                Terrain.Floor.SetTile(bound, tileBase);
                structure.FloorTiles.Add(tile);

            }
        }

        //Settings objects
        var objectsTilemap = prefab.StructureTilemap.Objects;
        objectsTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in objectsTilemap.cellBounds.allPositionsWithin)
        {
            if (objectsTilemap.HasTile(bound))
            {
                var tile = CurrentWorld.GetTile(bound.x, bound.y);
                var objectType = (BuildingTypeEnum)Enum.Parse(typeof(BuildingTypeEnum), objectsTilemap.GetTile(bound).name);
                CreateBuilding(tile.X, tile.Y, objectType);
            }
        }

        structure.Name = prefab.Name;
        structure.Type = prefab.Type;
        CurrentWorld.Structures.Add(structure);
    }

    public Object CreateWall(Tile tile,BuildingTypeEnum type,TileBase tileBase)
    {
        var wallObject = Instantiate(Resources.BuildingPrefabs.Wall, tile.Center, Quaternion.identity).GetComponent<Wall>();
        wallObject.Center = tile.Center;
        wallObject.BuildingType = BuildingTypes[type];
        tile.Object = wallObject;
        Terrain.Walls.SetTile(new Vector3Int(tile.X,tile.Y), tileBase);
        return wallObject;
    }

    public DroppedItem CreateDroppedItem(ItemTypeEnum item,int amount,Tile tile)
    {   
        if(tile.Object != null)
        {
            var obj = (DroppedItem)tile.Object;
            if(obj.Type == item && Resources.ItemsPrefabs.Prefabs[item].IsStackable)
            {
                obj.Amount += amount;
                return obj;
            }
        }
        var droppedItem = Instantiate(Resources.DroppedItemPrefab, tile.Center, Quaternion.identity).GetComponent<DroppedItem>();
        var itemType = Resources.ItemsPrefabs.Prefabs[item];
        
        droppedItem.Engine = this;
        droppedItem.Type = item;
        droppedItem.SpriteRenderer.sprite = itemType.Sprite;
        droppedItem.Amount = amount;
        // droppedItem.Name; ????
        tile.Object = droppedItem;
        return droppedItem;       
    }
}
