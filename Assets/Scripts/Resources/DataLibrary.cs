using Assets.Scripts.Main;
using Assets.Scripts.Main.Weather;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Terrain;
using Assets.Scripts.UI;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;
using UnityEngine.Video;

public static class DataLibrary
{
    public static TileBase RoofBase;

    public static TileSprites TileSprites;

    public static Dictionary<StructureTypeEnum, GameObject> StructurePrefabs = new();

    public static Dictionary<StructureTypeEnum, StructureContentData> SpecificStructureContent = new();

    public static Dictionary<StructureCategoryEnum, StructureContentData> OverallStructureContent = new();

    public static SpriteAtlas BuildingSprites;
    public static SpriteAtlas PlantSprites;

    public static Dictionary<MessageTypeEnum, List<Message>> Messages = new();

    public static Dictionary<PropertyEnum, Type> PropertyTypes = new();

    public static Dictionary<BuildingTypeEnum, BuildingType> BuildingTypes;

    public static Dictionary<BuildingTypeEnum, TileBase> WallTileBases = new();

    public static Dictionary<ItemTypeEnum, ItemType> Items = new();

    public static Dictionary<PlantTypeEnum, PlantType> Plants = new();

    public static Dictionary<WeatherTypeEnum, WeatherType> WeatherTypes = new();

    public static Dictionary<BiomeTypeEnum, Biome> Biomes = new();

    public static Dictionary<TerrainTypeEnum, TerrainTypeSettings> TerrainTypeSettings = new();

    public static GameObject DroppedItemPrefab;

    public static GameObject WallPrefab;

    public static TileBase WireTileBase;
    public static GameObject WirePrefab;
    public static GameObject BuildingPrefab;
    public static GameObject PlantPrefab;

    // UI prefabs
    public static GameObject ItemBorderedIcon;

    public static readonly Dictionary<ItemTypeEnum, PlantTypeEnum> SeedToPlant = new()
    {
        { ItemTypeEnum.AloeSeed, PlantTypeEnum.Aloe },
    };

    public static readonly List<PropertyEnum> PropertiesWithContent = new()
    {
        PropertyEnum.MainTerminal,
        PropertyEnum.SimpleTerminal,
        PropertyEnum.SimpleItemsContainer,
    };

    public static readonly Dictionary<PropertyCategoryEnum, Type> ContentPropertyTypes = new()
    {
        { PropertyCategoryEnum.ItemsContainer, typeof(ItemsContainerContentData) },
        { PropertyCategoryEnum.Terminal, typeof(MessageContentData) }
    };

    public static readonly Dictionary<StructureTypeEnum, StructureCategoryEnum> StructureCategories = new()
    {
        { StructureTypeEnum.MainStation, StructureCategoryEnum.MainStation },
        { StructureTypeEnum.SmallResearchStation, StructureCategoryEnum.ResearchFacility },
    };

    public static PropertyCategoryEnum GetPropertyCategory(PropertyEnum type) // Refactor later
    {
        switch (type) 
        {
            case PropertyEnum.MainTerminal:
                return PropertyCategoryEnum.Terminal;
            case PropertyEnum.SimpleTerminal:
                return PropertyCategoryEnum.Terminal;
            case PropertyEnum.SimpleItemsContainer:
                return PropertyCategoryEnum.ItemsContainer;
        }

        return PropertyCategoryEnum.None;
    }

    public static void Init()
    {
        JsonDataReader.Init();
        BuildingSprites = Resources.Load<SpriteAtlas>("Sprites/Objects/BuildingsAtlas");
        PlantSprites = Resources.Load<SpriteAtlas>("Sprites/Objects/PlantsSprites");
        RoofBase = Resources.Load<TileBase>("TileBases/Roof/MetalRoof");
        InitData();
        InitPropertyTypes();
        DroppedItemPrefab = Resources.Load<GameObject>("Prefabs/DroppedItem");
        WallPrefab = Resources.Load<GameObject>("Prefabs/Wall");
        WirePrefab = Resources.Load<GameObject>("Prefabs/Wire");
        BuildingPrefab = Resources.Load<GameObject>("Prefabs/BuildingPrefab");
        PlantPrefab = Resources.Load<GameObject>("Prefabs/PlantPrefab");
        WireTileBase = Resources.Load<TileBase>("TileBases/WiresRuleset");
        
        ItemBorderedIcon = Resources.Load<GameObject>("Prefabs/UI/ItemBorderedIcon");
        TileSprites = new TileSprites();
        LoadObjectsPrefabs();
        LoadStructurePrefabs();
        LoadWallPrefabs();
        InitTerrainTypeSettings();
    }

    private static void InitPropertyTypes()
    {
        var types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsSubclassOf(typeof(Property)) && !t.IsAbstract);
        foreach (var type in types)
        {
            var typeEnum = Enum.Parse<PropertyEnum>(type.Name);
            PropertyTypes.Add(typeEnum, type);
        }
    }

    private static void LoadObjectsPrefabs()
    {
        foreach (var thing in BuildingTypes)
        {
            Debug.Log(thing.Key);
            thing.Value.Prefab = Resources.Load<GameObject>("Prefabs/Things/" + thing.Value.Name.ToString());
        }
    }

    private static void LoadStructurePrefabs()
    {
        foreach (StructureTypeEnum type in Enum.GetValues(typeof(StructureTypeEnum)))
        {
            var prefab = Resources.Load<GameObject>($"Prefabs/Structures/{type}");
            if (prefab == null) continue;
            StructurePrefabs.Add(type, prefab);
        }
    }

    private static void LoadWallPrefabs()
    {
        foreach (var wall in WallTypes.All)
        {
            WallTileBases.Add(wall, Resources.Load<TileBase>($"TileBases/Walls/{wall}"));
        }
    }

    private static void InitTerrainTypeSettings()
    {
        TerrainTypeSettings.Add(TerrainTypeEnum.Plain, new TerrainTypeSettings()
        {
            Persistence = 0.05f,
            Lacunarity = 8f,
            Scale = 30,
            Octaves = 3,
            MinWallSetValue = 0.70f
        });

        TerrainTypeSettings.Add(TerrainTypeEnum.Hills, new TerrainTypeSettings()
        {
            Persistence = 0.05f,
            Lacunarity = 8f,
            Scale = 30,
            Octaves = 3,
            MinWallSetValue = 0.6f
        });

        TerrainTypeSettings.Add(TerrainTypeEnum.Mountains, new TerrainTypeSettings()
        {
            Persistence = 0.05f,
            Lacunarity = 8f,
            Scale = 30,
            Octaves = 3,
            MinWallSetValue = 0.5f
        });
    }

    private static void InitData()
    {
        BuildingTypes = JsonDataReader.DeserializeObjects<BuildingTypeEnum, BuildingType>("Things");

        foreach (var thing in BuildingTypes.Values)
        {
            if (thing.IsRotatable)
            {
                thing.Sprite = BuildingSprites.GetSprite(thing.Type.ToString() + "_E");
                thing.Sprite_N = BuildingSprites.GetSprite(thing.Type.ToString() + "_N");
                thing.Sprite_W = BuildingSprites.GetSprite(thing.Type.ToString() + "_W");
                thing.Sprite_S = BuildingSprites.GetSprite(thing.Type.ToString() + "_S");
                continue;
            }

            thing.Sprite = BuildingSprites.GetSprite(thing.Type.ToString());
        }

        Biomes = JsonDataReader.DeserializeObjects<BiomeTypeEnum, Biome>("Biomes");
        Items = JsonDataReader.DeserializeObjects<ItemTypeEnum, ItemType>("Items");
        Plants = JsonDataReader.DeserializeObjects<PlantTypeEnum, PlantType>("Plants");
        foreach (var plant in Plants.Values)
        {
            plant.Stage1 = PlantSprites.GetSprite(plant.Type.ToString() + "_0");
            plant.Stage2 = PlantSprites.GetSprite(plant.Type.ToString() + "_1");
            plant.Stage3 = PlantSprites.GetSprite(plant.Type.ToString() + "_2");
        }

        Messages = JsonDataReader.DeserializeObjects<MessageTypeEnum, List<Message>>("Messages");
        SpecificStructureContent = JsonDataReader.DeserializeObjects<StructureTypeEnum, StructureContentData>("SpecificStructureContent");
        OverallStructureContent = JsonDataReader.DeserializeObjects<StructureCategoryEnum, StructureContentData>("OverallStructureContent");
        WeatherTypes = JsonDataReader.DeserializeObjects<WeatherTypeEnum, WeatherType>("Weathers");

        foreach (var item in Items.Values)
        {
            item.Sprite = Resources.Load<Sprite>(item.SpritePath);
        }
    }
}
