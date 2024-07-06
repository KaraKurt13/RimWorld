using Assets.Scripts.Main;
using Assets.Scripts.Objects;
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

    public Thing CreateThing(ThingTypeEnum type, ThingOrientation orientation, Tile initTile)
    {
        var thingType = DataLibrary.ObjectTypes[type];
        var width = thingType.Width;
        var height = thingType.Height;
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
                    case ThingOrientation.E:
                        nextTile = CurrentWorld.GetTile(x + i, y + j);
                        break;
                    case ThingOrientation.N:
                        nextTile = CurrentWorld.GetTile(x - j, y + i);
                        break;
                    case ThingOrientation.W:
                        nextTile = CurrentWorld.GetTile(x - i, y - j);
                        break;
                    case ThingOrientation.S:
                        nextTile = CurrentWorld.GetTile(x + j, y - i);
                        break;
                }

                tiles.Add(nextTile);
            }
        }

        var thingCenter = new Vector2();

        foreach (var tile in tiles)
        {
            thingCenter.x += tile.Center.x;
            thingCenter.y += tile.Center.y;
        }

        thingCenter = thingCenter / tiles.Count;
        var thing = Instantiate(DataLibrary.BasicBuildingPrefab, thingCenter, Quaternion.identity).GetComponent<Thing>();
        if (thingType.IsVisionObstacle) thing.Collider.gameObject.layer = LayerMask.NameToLayer("VisionBlock");

        foreach (var altState in thingType.AltStateNames)
        {
            var sprite = DataLibrary.BuildingSprites.GetSprite(thingType.Type.ToString() + "_" + orientation.ToString() + "_" + altState);
            thing.AltStateSprites.Add(altState, sprite);
        }

        if (thingType.AltStateNames.Count != 0)
        {
            thing.Renderer.sprite = thing.AltStateSprites.Values.First();
        }
        else
        {
            if (thingType.Type == ThingTypeEnum.MainTerminal || thingType.Type == ThingTypeEnum.MetalDoor)
            {
                thing.Renderer.sprite = DataLibrary.BuildingSprites.GetSprite(thingType.Type.ToString() + "_" + orientation.ToString());
            }
            else // temp
            {
                thing.Renderer.sprite = DataLibrary.BuildingSprites.GetSprite(thingType.Type.ToString());
            }
        }

        var colliderSize = new Vector3(thingType.Width * Constants.TileSize, thingType.Height * Constants.TileSize);
        thing.Collider.size = colliderSize;
        thing.TriggerCollider.size = colliderSize;
        thing.Engine = this;
        thing.Type = thingType;
        thing.Center = thingCenter;
        thing.Orientation = orientation;
        if (thing.Type.InteractionType != BuildingInteractionTypeEnum.None) thing.Collider.gameObject.tag = "InteractibleObject";
        float rotation = 0;

        switch (orientation)
        {
            case ThingOrientation.E:
                rotation = 0;
                break;
            case ThingOrientation.N:
                rotation = 90f;
                break;
            case ThingOrientation.W:
                rotation = 180f;
                break;
            case ThingOrientation.S:
                rotation = 270f;
                break;
        }

        thing.Collider.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);

        foreach (var tile in tiles)
        {
            tile.Thing = thing;
            tile.UpdateTileDueToObject();
            thing.Tiles.Add(tile);
        }

        thing.InitProperties();
        if (thing.Properties.Any(t => t.Key == PropertyTypeEnum.OxygenProducer))
        {
            OxygenSystem.OxygenProducers.Add(thing);
        }

        return thing;
    }

    public Thing CreateBuilding(ThingTypeEnum type, ThingOrientation orientation, Tile initTile)
    {
        var buildingType = DataLibrary.ObjectTypes[type];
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
                    case ThingOrientation.E:
                        nextTile = CurrentWorld.GetTile(x + i, y + j);
                        break;
                    case ThingOrientation.N:
                        nextTile = CurrentWorld.GetTile(x - j, y + i);
                        break;
                    case ThingOrientation.W:
                        nextTile = CurrentWorld.GetTile(x - i, y - j);
                        break;
                    case ThingOrientation.S:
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
        var building = Instantiate(DataLibrary.BasicBuildingPrefab, buildingCenter, Quaternion.identity).GetComponent<Thing>();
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
            if (buildingType.Type == ThingTypeEnum.MainTerminal || buildingType.Type == ThingTypeEnum.MetalDoor)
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
        building.Type = buildingType;
        building.Center = buildingCenter;
        building.Orientation = orientation;
        if (building.Type.InteractionType != BuildingInteractionTypeEnum.None) building.Collider.gameObject.tag = "InteractibleObject";
        float rotation = 0;

        switch (orientation)
        {
            case ThingOrientation.E:
                rotation = 0;
                break;
            case ThingOrientation.N:
                rotation = 90f;
                break;
            case ThingOrientation.W:
                rotation = 180f;
                break;
            case ThingOrientation.S:
                rotation = 270f;
                break;
        }

        building.Collider.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);

        foreach(var tile in tiles)
        {
            tile.Thing = building;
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
    
    public Thing CreateWall(Tile tile, ThingTypeEnum type)
    {
        if (tile.Thing != null) return null;

        var wallObject = Instantiate(DataLibrary.WallPrefab, tile.Center, Quaternion.identity).GetComponent<Thing>();
        var tileBase = DataLibrary.WallTileBases[type];
        wallObject.Engine = this;
        wallObject.Center = tile.Center;
        wallObject.Type = DataLibrary.ObjectTypes[type];
        wallObject.Tiles.Add(tile);
        wallObject.InitProperties();
        tile.Thing = wallObject;
        tile.UpdateTileDueToObject();
        Terrain.Walls.SetTile(new Vector3Int(tile.X,tile.Y), tileBase);
        return wallObject;
    }

    public DroppedItem CreateDroppedItem(ItemTypeEnum item,int amount,Tile tile)
    {   
        if(tile.Thing != null)
        {
            var obj = (DroppedItem)tile.Thing;
            if(obj.ItemType == item && DataLibrary.Items[item].IsStackable)
            {
                obj.Amount += amount;
                return obj;
            }
        }
        var droppedItem = Instantiate(DataLibrary.DroppedItemPrefab, tile.Center, Quaternion.identity).GetComponent<DroppedItem>();
        var itemType = DataLibrary.Items[item];
        
        droppedItem.Engine = this;
        droppedItem.ItemType = item;
        droppedItem.SpriteRenderer.sprite = itemType.Sprite;
        droppedItem.Amount = amount;
        droppedItem.Tiles.Add(tile);
        // droppedItem.Name; ????
        tile.Thing = droppedItem;
        return droppedItem;
    }

    /*public GatheringObject CreateGatheringObject(GatheringObjectTypeEnum type, Tile center)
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
            tile.Thing = gatheringObject;
            gatheringObject.Tiles.Add(tile);
        }
        return gatheringObject;
    }*/
}
