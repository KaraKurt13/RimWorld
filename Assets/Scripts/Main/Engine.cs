using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Main.AIAgression;
using Assets.Scripts.Main.Events;
using Assets.Scripts.Main.Weather;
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

    public ConstructionSystem ConstructionSystem;

    public GameEventSystem EventSystem;

    public WeatherSystem WeatherSystem;

    public TimeController TimeController;

    public TemperatureSystem TemperatureSystem;

    public AIAggressionController AIAggressionController;

    public VisionController VisionController;

    public List<Room> Rooms = new();

    public List<PowerNetwork> PowerNetworks = new();

    public List<Plant> Plants = new();

    public InterfaceController InterfaceController;

    private void Awake()
    {
        Find.Engine = this;
        Find.TimeController = TimeController;
        Find.InterfaceController = InterfaceController;
        Find.Player = Player;
        EventSystem = new GameEventSystem();
        TemperatureSystem = new TemperatureSystem();
        AIAggressionController = new();
        Find.EventSystem = EventSystem;
        Find.WeatherSystem = WeatherSystem;
        Find.TemperatureSystem = TemperatureSystem;
        Find.AIAgressionController = AIAggressionController;
    }

    private void Init()
    {
        TilemapHelper.Engine = this;
        TimeController.Init();
        OxygenSystem = new(this);
        CurrentWorld = new WorldTile();
        CurrentWorld.Engine = this;
        CurrentWorld.InitTerrain();
        Find.CurrentWorld = CurrentWorld;
        foreach (var tile in CurrentWorld.GetAllTiles())
        {
            tile.UpdateObjectsRendering();
        }
        TemperatureSystem.Init();
        WeatherSystem.Init();
        VisionController.Init();
        Player.Init();
        InterfaceController.Init();
        VisionController.UpdatePlayerVision();
        Find.EventSystem.ExecuteStartEvents();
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
        TimeController.Tick();
        WeatherSystem.Tick();
        TemperatureSystem.Tick();
        EventSystem.Tick();
        OxygenSystem.Tick();
        foreach (var network in PowerNetworks) network.Tick();
    }

    public Building CreateBuilding(BuildingTypeEnum type, ThingOrientation orientation, Tile initTile)
    {
        var buildingType = DataLibrary.BuildingTypes[type];
        var width = buildingType.Width;
        var height = buildingType.Height;
        var x = initTile.X;
        var y = initTile.Y;
        var tiles = TilemapHelper.GetOrientationTiles(orientation, x, y, width, height);
        var id = GetNextId();

        var thingCenter = TilemapHelper.GetThingCenter(initTile, type, orientation);

        var building = Instantiate(DataLibrary.BuildingPrefab, thingCenter, Quaternion.identity).GetComponent<Building>();
        building.Engine = this;
        building.Type = buildingType;
        building.SpecificType = buildingType;
        building.Center = thingCenter;
        building.Orientation = orientation;
        building.gameObject.name = $"{building.Type.Name}{id}";

        var colliderSize = new Vector2(Constants.TileSize * width, Constants.TileSize * height);
        if (buildingType.IsObstacle)
        {
            building.Collider.enabled = true;
            building.Collider.size = colliderSize;
        }
        if (buildingType.IsVisionObstacle) building.Collider.gameObject.layer = LayerMask.NameToLayer("VisionBlock");
        building.TriggerCollider.size = colliderSize;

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
            building.Renderer.sprite = building.SpecificType.GetSprite(orientation);
        }

        if (building.ThingCategory != ThingCategoryEnum.None) building.TriggerCollider.gameObject.tag = "InteractibleObject";

        var rotation = Constants.GetOrientationRotation(orientation);
        building.CollidersContainer.transform.localEulerAngles = new Vector3(0, 0, rotation);

        foreach (var tile in tiles)
        {
            tile.Building = building;
            tile.UpdateTileDueToObject();
            building.Tiles.Add(tile);
        }
        var chunks = tiles.Select(t => t.Chunk).Distinct();
        foreach (var chunk in chunks)
        {
            chunk.RecalculateTiles();
        }

        building.InitProperties();

        return building;
    }
    
    public Building CreateWall(Tile tile, BuildingTypeEnum type)
    {
        if (tile.Building != null) return null;

        var wallObject = Instantiate(DataLibrary.WallPrefab, tile.Center, Quaternion.identity).GetComponent<Building>();
        var tileBase = DataLibrary.WallTileBases[type];
        var wallType = DataLibrary.BuildingTypes[type];
        wallObject.Engine = this;
        wallObject.Center = tile.Center;
        wallObject.Type = wallType;
        wallObject.SpecificType = wallType;
        wallObject.Tiles.Add(tile);
        //wallObject.InitProperties();
        wallObject.Name = wallType.Name;
        tile.Building = wallObject;
        tile.UpdateTileDueToObject();
        tile.Chunk.RecalculateTiles();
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

    public Plant CreatePlant(Tile tile, PlantTypeEnum type)
    {
        var plant = Instantiate(DataLibrary.PlantPrefab, tile.Center, Quaternion.identity).GetComponent<Plant>();
        var plantType = DataLibrary.Plants[type];
        plant.Engine = this;
        plant.Center = tile.Center;
        plant.Tiles.Add(tile);
        plant.Type = plantType;
        plant.SpecificType = plantType;
        plant.SetGrowthStage(PlantGrowthStage.Seedling);
        tile.Plant = plant;
        Plants.Add(plant);
        plant.StartGrowing();
        return plant;
    }

    public DroppedItem CreateDroppedItem(ItemTypeEnum item,int amount,Tile tile)
    {   
        if(tile.Building != null)
        {
            var obj = (DroppedItem)tile.Building;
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
        droppedItem.Type = itemType;
        droppedItem.SpecificType = itemType;
        droppedItem.Renderer.sprite = itemType.Sprite;
        droppedItem.Amount = amount;
        droppedItem.Tiles.Add(tile);
        droppedItem.Center = tile.Center;
        droppedItem.Name = itemType.Name;
        tile.Building = droppedItem;
        return droppedItem;
    }

    private int _id;

    private string GetNextId()
    {
        return $"[{++_id}]";
    }
}
