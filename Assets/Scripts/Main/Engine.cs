using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Engine : MonoBehaviour
{
    public TileSprites TileSprites;

    public Player Player;

    public Resources Resources;

    public World World;

    public Dictionary<BuildingTypeEnum, BuildingType> BuildingTypes;

    private void Init()
    {
        World.InitTerrain();
        CreateBuilding(1, 1, BuildingTypeEnum.Computer);
    }

    public void Start()
    {
        BuildingTypes = TypeDictionaryConstructor.GetBuildingTypes(this);
        Init();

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
                var tile = World.GetTile(x + i, y + j);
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
        foreach(var tile in tiles)
        {
            tile.Object = building;
        }
    }
}
