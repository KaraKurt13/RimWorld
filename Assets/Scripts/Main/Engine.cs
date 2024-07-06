using Assets.Scripts.Main;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Terrain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Engine : MonoBehaviour
{
    public Player Player;

    public Terrain Terrain;

    public WorldTile CurrentWorld;

    public OxygenSystem OxygenSystem;

    public List<Room> Rooms = new();

    public InterfaceController InterfaceController;

    private void Init()
    {
        TilemapHelper.Engine = this;
        OxygenSystem = new(this);
        CurrentWorld = new WorldTile();
        CurrentWorld.Engine = this;
        CurrentWorld.InitTerrain();
        Player.Init();
        InterfaceController.Init();
    }

    public void Start()
    {
        Init();
    }

    private void Update()
    {
        OxygenSystem.Tick();
    }

    public Building CreateBuilding(BuildingTypeEnum type, ObjectOrientationEnum orientation, Tile initTile)
    {
        var buildingType = DataLibrary.BuildingTypes[type];
        var width = buildingType.Width;
        var height = buildingType.Height;
        var tiles = new List<Tile>();
        var x = initTile.X;
        var y = initTile.Y;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Tile nextTile = null;
                switch (orientation)
                {
                    case ObjectOrientationEnum.E:
                        nextTile = CurrentWorld.GetTile(x + i, y + j);
                        break;
                    case ObjectOrientationEnum.N:
                        nextTile = CurrentWorld.GetTile(x - j, y + i);
                        break;
                    case ObjectOrientationEnum.W:
                        nextTile = CurrentWorld.GetTile(x - i, y - j);
                        break;
                    case ObjectOrientationEnum.S:
                        nextTile = CurrentWorld.GetTile(x + j, y - i);
                        break;
                }

                tiles.Add(nextTile);
            }
        }

        var buildingCenter = new Vector2();

        foreach(var tile in tiles)
        {
            buildingCenter.x += tile.Center.x;
            buildingCenter.y += tile.Center.y;
        }

        buildingCenter = buildingCenter / tiles.Count;
        var building = Instantiate(DataLibrary.BasicBuildingPrefab, buildingCenter, Quaternion.identity).GetComponent<Building>();
        if (buildingType.IsVisionObstacle) building.Collider.gameObject.layer = LayerMask.NameToLayer("VisionBlock");

        foreach (var altState in buildingType.AltStateNames)
        {
            var sprite = DataLibrary.BuildingSprites.GetSprite(buildingType.Type.ToString() + "_" + orientation.ToString() + "_" + altState);
            building.AltStateSprites.Add(altState, sprite);
        }

        if (buildingType.AltStateNames.Count != 0)
        {
            building.Renderer.sprite = building.AltStateSprites.Values.First();
        }
        else
        {
            if (buildingType.Type == BuildingTypeEnum.MainTerminal || buildingType.Type == BuildingTypeEnum.MetalDoor)
            {
                building.Renderer.sprite = DataLibrary.BuildingSprites.GetSprite(buildingType.Type.ToString() + "_" + orientation.ToString());
            }
            else // temp
            {
                building.Renderer.sprite = DataLibrary.BuildingSprites.GetSprite(buildingType.Type.ToString());
            }
        }

        var colliderSize = new Vector3(buildingType.Width * Constants.TileSize, buildingType.Height * Constants.TileSize);
        building.Collider.size = colliderSize;
        building.TriggerCollider.size = colliderSize;
        building.Engine = this;
        building.BuildingType = buildingType;
        building.Center = buildingCenter;
        building.Orientation = orientation;
        if (building.BuildingType.InteractionType != BuildingInteractionTypeEnum.None) building.Collider.gameObject.tag = "InteractibleObject";
        float rotation = 0;

        switch (orientation)
        {
            case ObjectOrientationEnum.E:
                rotation = 0;
                break;
            case ObjectOrientationEnum.N:
                rotation = 90f;
                break;
            case ObjectOrientationEnum.W:
                rotation = 180f;
                break;
            case ObjectOrientationEnum.S:
                rotation = 270f;
                break;
        }

        building.Collider.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);

        foreach(var tile in tiles)
        {
            tile.Object = building;
            tile.UpdateTileDueToObject();
            building.Tiles.Add(tile);
        }

        building.InitProperties();
        if (building.Properties.Any(t => t.Key == PropertyTypeEnum.OxygenProducer))
        {
            OxygenSystem.OxygenProducers.Add(building);
        }

        return building;
    }
    
    public Wall CreateWall(Tile tile, BuildingTypeEnum type)
    {
        if (tile.Object != null) return null;

        var wallObject = Instantiate(DataLibrary.WallPrefab, tile.Center, Quaternion.identity).GetComponent<Wall>();
        var tileBase = DataLibrary.WallTileBases[type];
        wallObject.Engine = this;
        wallObject.Center = tile.Center;
        wallObject.BuildingType = DataLibrary.BuildingTypes[type];
        wallObject.Tiles.Add(tile);
        wallObject.InitProperties();
        tile.Object = wallObject;
        tile.UpdateTileDueToObject();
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
        var droppedItem = Instantiate(DataLibrary.DroppedItemPrefab, tile.Center, Quaternion.identity).GetComponent<DroppedItem>();
        var itemType = DataLibrary.Items[item];
        
        droppedItem.Engine = this;
        droppedItem.Type = item;
        droppedItem.SpriteRenderer.sprite = itemType.Sprite;
        droppedItem.Amount = amount;
        droppedItem.Tiles.Add(tile);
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
