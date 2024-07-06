using Assets.Scripts.Objects;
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

    public static Dictionary<ThingTypeEnum, ThingType> ObjectTypes;

    public static Dictionary<ThingTypeEnum, GameObject> ObjectsPrefabs;

    public static Dictionary<ThingTypeEnum, TileBase> WallTileBases;

    public static Dictionary<ItemTypeEnum, Item> Items = new();

    public static Dictionary<BiomeTypeEnum, Biome> Biomes = new();

    public static Dictionary<TerrainTypeEnum, TerrainTypeSettings> TerrainTypeSettings = new();

    public static GameObject DroppedItemPrefab;

    public static GameObject WallPrefab;

    public static void Init()
    {
        DroppedItemPrefab = Resources.Load<GameObject>("Prefabs/DroppedItem");
        BasicBuildingPrefab = Resources.Load<GameObject>("Prefabs/Building");
        WallPrefab = Resources.Load<GameObject>("Prefabs/Things/Wall");
        BasicStone = Resources.Load<RuleTile>("TileBases/Walls/RockWall");
        BuildingSprites = Resources.Load<SpriteAtlas>("Sprites/Objects/BuildingsAtlas");
        TileSprites = new TileSprites();
        ObjectTypes = XmlDataReader.InitObjectsData();
        Debug.Log(ObjectTypes.Count);
        Items = XmlDataReader.InitItemsData();
        Biomes = XmlDataReader.InitBiomesData();
        LoadObjectsPrefabs();
        LoadStructurePrefabs();
        LoadWallPrefabs();
        InitTerrainTypeSettings();
    }

    private static void LoadObjectsPrefabs()
    {
        ObjectsPrefabs = new();

        foreach (ThingTypeEnum type in System.Enum.GetValues(typeof(ThingTypeEnum)))
        {
            var objectPrefab = Resources.Load<GameObject>("Prefabs/Building/" + type.ToString());
            if (objectPrefab == null) continue;
            ObjectsPrefabs.Add(type, objectPrefab);
        }

    }

    private static void LoadStructurePrefabs()
    {
        var prefab = Resources.Load<GameObject>("Prefabs/StructureTilemap");
        StructurePrefabs.Add(prefab.GetComponent<StructureTilemap>() );
    }

    private static void LoadWallPrefabs()
    {
        WallTileBases = new();
        WallTileBases.Add(ThingTypeEnum.RockWall, Resources.Load<TileBase>("TileBases/Walls/RockWall"));
        WallTileBases.Add(ThingTypeEnum.MetalWall, Resources.Load<TileBase>("TileBases/Walls/MetalWall"));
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
