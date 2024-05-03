using Assets.Scripts.Terrain;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;

public static class DataLibrary
{
    public static TileSprites TileSprites;

    public static TileBase BasicStone;

    public static List<StructureTilemap> StructurePrefabs = new();

    public static SpriteAtlas BuildingSprites;

    public static GameObject BasicBuildingPrefab;

    public static Dictionary<BuildingTypeEnum, GameObject> BuildingPrefabs;

    public static Dictionary<BuildingTypeEnum, TileBase> WallTileBases;

    public static Dictionary<GatheringObjectTypeEnum, GatheringObjectType> GatheringTypes;

    public static Dictionary<BuildingTypeEnum, BuildingType> BuildingTypes;

    public static Dictionary<ItemTypeEnum, Item> Items = new();

    public static Dictionary<BiomeTypeEnum, Biome> Biomes = new();

    public static Dictionary<TerrainTypeEnum, TerrainTypeSettings> TerrainTypeSettings = new();

    public static GameObject DroppedItemPrefab;

    public static GameObject WallPrefab;

    public static void Init()
    {
        DroppedItemPrefab = Resources.Load<GameObject>("Prefabs/DroppedItem");
        BasicBuildingPrefab = Resources.Load<GameObject>("Prefabs/Building");
        WallPrefab = Resources.Load<GameObject>("Prefabs/Building/Wall");
        BasicStone = Resources.Load<RuleTile>("TileBases/Walls/RockWall");
        BuildingSprites = Resources.Load<SpriteAtlas>("Sprites/Objects/BuildingsAtlas");
        TileSprites = new TileSprites();
        Items = XmlDataReader.InitItemsData();
        GatheringTypes = XmlDataReader.InitData();
        BuildingTypes = XmlDataReader.InitBuildingTypes();
        Biomes = XmlDataReader.InitBiomesData();
        LoadBuildingPrefabs();
        LoadStructurePrefabs();
        LoadWallPrefabs();
        InitTerrainTypeSettings();
        //BiomeResources.Init();
    }

    private static void LoadBuildingPrefabs()
    {
        BuildingPrefabs = new();
        //BuildingTypes = new();

        foreach (BuildingTypeEnum type in System.Enum.GetValues(typeof(BuildingTypeEnum)))
        {
            var buildingPrefab = Resources.Load<GameObject>("Prefabs/Building/" + type.ToString());
            if (buildingPrefab == null) continue;
            BuildingPrefabs.Add(type, buildingPrefab);

            //var buildingType = Type.GetType(type.ToString());
            //BuildingTypes.Add(type, (BuildingType)Activator.CreateInstance(buildingType));
        }

    }

    private static void LoadStructurePrefabs()
    {
        var prefab = Resources.Load<GameObject>("Prefabs/StructureTilemap");
        Debug.Log(prefab);
        StructurePrefabs.Add(prefab.GetComponent<StructureTilemap>());
    }

    private static void LoadWallPrefabs()
    {
        WallTileBases = new();
        WallTileBases.Add(BuildingTypeEnum.RockWall, Resources.Load<TileBase>("TileBases/Walls/RockWall"));
        WallTileBases.Add(BuildingTypeEnum.MetalWall, Resources.Load<TileBase>("TileBases/Walls/MetalWall"));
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
            MinWallSetValue = 0.68f
        });

        TerrainTypeSettings.Add(TerrainTypeEnum.Mountains, new TerrainTypeSettings()
        {
            Persistence = 0.05f,
            Lacunarity = 8f,
            Scale = 30,
            Octaves = 3,
            MinWallSetValue = 0.65f
        });
    }
}
