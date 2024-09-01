using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Terrain;
using Assets.Scripts.UI;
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

    public TilemapTerrain Terrain;

    public WorldTile CurrentWorld;

    public OxygenSystem OxygenSystem;

    public TimeController TimeController;

    public VisionController VisionController;

    public List<Room> Rooms = new();

    public List<PowerNetwork> PowerNetworks = new();

    public InterfaceController InterfaceController;

    private void Init()
    {
        TilemapHelper.Engine = this;
        TimeController.Init();
        OxygenSystem = new(this);
        CurrentWorld = new WorldTile();
        CurrentWorld.Engine = this;
        CurrentWorld.InitTerrain();
        foreach (var tile in CurrentWorld.GetAllTiles())
        {
            tile.UpdateObjectsRendering();
        }

        VisionController.Init();
        Player.Init();
        InterfaceController.Init();
        VisionController.UpdatePlayerVision();
    }

    public void TimeOfDayUpdate(TimeOfDay time)
    {
        Player.TimeOfDayUpdate(time);
    }

    public void Start()
    {
        Init();
    }

    private void FixedUpdate()
    {
        OxygenSystem.Tick();
        foreach (var network in PowerNetworks) network.Tick();
    }

    public Thing CreateThing(ThingTypeEnum type, ThingOrientation orientation, Tile initTile)
    {
        var thingType = DataLibrary.ThingTypes[type];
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

        var thing = Instantiate(DataLibrary.BasicThingPrefab, thingCenter, Quaternion.identity).GetComponent<Thing>();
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

        thing.Engine = this;
        thing.Type = thingType;
        thing.Center = thingCenter;
        thing.Orientation = orientation;
        if (thing.Type.ThingCategory != ThingCategoryEnum.None) thing.TriggerCollider.gameObject.tag = "InteractibleObject";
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

        if (thing.Collider != null) thing.Collider.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);
        if (thing.TriggerCollider != null) thing.TriggerCollider.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);

        foreach (var tile in tiles)
        {
            tile.Thing = thing;
            tile.UpdateTileDueToObject();
            thing.Tiles.Add(tile);
        }

        thing.InitProperties();
        if (thing.Property?.Type == PropertyEnum.OxygenProducer)
        {
            OxygenSystem.OxygenProducers.Add(thing);
        }

        return thing;
    }
    
    public Thing CreateWall(Tile tile, ThingTypeEnum type)
    {
        if (tile.Thing != null) return null;

        var wallObject = Instantiate(DataLibrary.WallPrefab, tile.Center, Quaternion.identity).GetComponent<Thing>();
        var tileBase = DataLibrary.WallTileBases[type];
        wallObject.Engine = this;
        wallObject.Center = tile.Center;
        wallObject.Type = DataLibrary.ThingTypes[type];
        wallObject.Tiles.Add(tile);
        wallObject.InitProperties();
        tile.Thing = wallObject;
        tile.UpdateTileDueToObject();
        Terrain.SetWall(tile.X, tile.Y, tileBase);
        return wallObject;
    }

    public Thing CreateWire(Tile tile, bool destructible)
    {
        if (tile.Wire != null) return null;

        var wireObject = Instantiate(DataLibrary.WirePrefab, tile.Center, Quaternion.identity).GetComponent<Wire>();
        wireObject.Engine = this;
        wireObject.Center = tile.Center;
        wireObject.IsDestructible = destructible;
        wireObject.Tiles.Add(tile);
        new PowerNetwork(this, new List<Wire>() { wireObject });
        tile.Wire = wireObject;
        tile.UpdatePowerNetwork();
        Terrain.SetWire(tile.X, tile.Y, DataLibrary.WireTileBase);
        return wireObject;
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
}
