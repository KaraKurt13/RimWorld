using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MapUIGenerator : MonoBehaviour
{
    public GameObject TilePrefab;

    public Transform TilesContainer;

    private MapTileInfo[,] map;
    private int width = 50;
    private int height = 50;

    [SerializeField]
    private TextMeshProUGUI _biome, _terrain, _coordinates;

    private void Start()
    {
        map = new MapTileInfo[width, height];
        GenerateMap();
        GenerateUI();
    }

    void GenerateMap()
    {
        // At first generate biomes, then add perlin noise above to create relief map
        GenerateBiomes();
        GenerateTerrain();
    }

    void GenerateUI()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j< height; j++)
            {
                var tile = Instantiate(TilePrefab, TilesContainer);
                switch (map[i, j].BiomeType)
                {
                    case BiomeTypeEnum.RedWasteland:
                        {
                            tile.GetComponent<Image>().color = Color.magenta;
                            break;
                        }
                        case BiomeTypeEnum.RockyWasteland: 
                        {
                            tile.GetComponent<Image>().color = Color.green;
                            break;
                        }
                    case BiomeTypeEnum.IcyWasteland:
                        {
                            tile.GetComponent<Image>().color = Color.blue;
                            break;
                        }
                }
                var x = i;
                var y = j;
                tile.GetComponent<Button>().onClick.AddListener(() => { Debug.Log(x + "   " + y); DisplayTileInfo(map[x, y]); });  
            }
        }
    }

    void DisplayTileInfo(MapTileInfo info)
    {
        _biome.text = info.BiomeType.ToString();
        _terrain.text = info.TerrainType.ToString();
        _coordinates.text = info.X.ToString() + " | " + info.Y.ToString();
    }

    void GenerateBiomes()
    {
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, 15f, 5, Random.Range(0,1000f)); //change to another noise generator
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tileInfo = map[i, j] = new MapTileInfo();
                tileInfo.X = i; 
                tileInfo.Y = j;
                var value = gen[i, j];
                if (value >= 0 && value <= 0.33)
                {
                    tileInfo.BiomeType = BiomeTypeEnum.RedWasteland;
                }
                else
                {
                    if (value >= 0.34 && value <= 0.67)
                    {
                        tileInfo.BiomeType = BiomeTypeEnum.IcyWasteland;
                    }
                    else
                    {
                        tileInfo.BiomeType = BiomeTypeEnum.RockyWasteland;
                    }
                }
            }
        }

    }

    void GenerateTerrain()
    {
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, 10f, 10, Random.Range(0, 1000f));
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var value = gen[i, j];
                if (value >= 0 && value <= 0.33)
                {
                    map[i, j].TerrainType = TerrainTypeEnum.Plain;
                }
                else
                {
                    if (value >= 0.34 && value <= 0.67)
                    {
                        map[i, j].TerrainType = TerrainTypeEnum.Hills;
                    }
                    else
                    {
                        map[i, j].TerrainType = TerrainTypeEnum.Mountains;
                    }
                }
            }
        }
    }
}
