using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Engine : MonoBehaviour
{
    public Player Player;

    public DataLibrary Resources;

    public Terrain Terrain;

    public WorldTile CurrentWorld;

    public DataLibrary DataLibrary;

    public Dictionary<BuildingTypeEnum, BuildingType> BuildingTypes;

    public InterfaceController InterfaceController;

    private void Init()
    {
        Resources.Init();
        CurrentWorld = new WorldTile();
        CurrentWorld.Engine = this;
        CurrentWorld.InitTerrain(BiomeTypeEnum.RockyWasteland, Assets.Scripts.Terrain.TerrainTypeEnum.Plain, UnityEngine.Random.Range(0,1000f));
        Player.Init();
        InterfaceController.Init();
    }

    public void Start()
    {
        BuildingTypes = TypeDictionaryConstructor.GetBuildingTypes(this);
        Init();
    }

    private void InitWorldTile()
    {
        var worldTile = GameManager.CurrentWorldTile;
        var groundTerrain = Terrain.Ground;
        foreach (var tile in worldTile.GetAllTiles())
        {
           var groundType = DataLibrary.TileSprites.GetGroundTile(tile.GroundType);
           groundTerrain.SetTile(new Vector3Int(tile.X, tile.Y, 0), groundType);
           var obj = tile.Object;
           if (obj != null)
           {
                switch (obj.ObjectType)
                {
                    case ObjectTypeEnum.Building:
                        CreateBuilding(tile.X, tile.Y, (Building)obj.buildinmg)
                        break;
                    case ObjectTypeEnum.DroppedItem:
                        break;
                    case ObjectTypeEnum.GatheringObject:
                        break;
                    case ObjectTypeEnum.Wall:
                        break;
                    case ObjectTypeEnum.Trader:
                        break;
                }
           }
        }
    }

    public Building CreateBuilding(int x, int y, BuildingTypeEnum type)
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
        if (building.BuildingType is IItemsContainer) // TODO: Add unique settings for building depending on type
        {
            building.Container = (building.BuildingType as IItemsContainer).CreateItemsContainer();

        }
        foreach(var tile in tiles)
        {
            tile.Object = building;
            building.Tiles.Add(tile);
        }
        return building;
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

    public Wall CreateWall(Tile tile,BuildingTypeEnum type,TileBase tileBase)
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
            if(obj.Type == item && DataLibrary.Items[item].IsStackable)
            {
                obj.Amount += amount;
                return obj;
            }
        }
        var droppedItem = Instantiate(Resources.DroppedItemPrefab, tile.Center, Quaternion.identity).GetComponent<DroppedItem>();
        var itemType = DataLibrary.Items[item];
        
        droppedItem.Engine = this;
        droppedItem.Type = item;
        droppedItem.SpriteRenderer.sprite = itemType.Sprite;
        droppedItem.Amount = amount;
        // droppedItem.Name; ????
        tile.Object = droppedItem;
        return droppedItem;
    }

    public GatheringObject CreateGatheringObject(GatheringObjectTypeEnum type, Tile center)
    {
        var gatherType = DataLibrary.GatheringTypes[type];

        var sizeX = gatherType.Width;
        var sizeY = gatherType.Height;
        var tiles = new List<Tile>();

        var x = center.X;
        var y = center.Y;
        for (int i = 0; i < sizeX; i++)
        {
            for (int j = 0; j < sizeY; j++)
            {
                var tile = CurrentWorld.GetTile(x + i, y + j);
                tiles.Add(tile);
            }
        }

        var gatheringCenter = new Vector2();

        foreach (var tile in tiles)
        {
            gatheringCenter += tile.Center;
            //gatheringCenter.x += tile.Center.x;
            //gatheringCenter.y += tile.Center.y;
        }
        gatheringCenter = gatheringCenter / tiles.Count;

        var gatheringObject = Instantiate(gatherType.Prefab, gatheringCenter, Quaternion.identity).GetComponent<GatheringObject>();
        gatheringObject.Engine = this;
        gatheringObject.Type = gatherType;
        gatheringObject.Center = gatheringCenter;
        foreach (var tile in tiles)
        {
            tile.Object = gatheringObject;
            gatheringObject.Tiles.Add(tile);
        }
        return gatheringObject;
    }
}
