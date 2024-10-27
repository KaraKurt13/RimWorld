using Assets.Scripts.Terrain;
using Assets.Scripts.UI;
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

    public Sprite RedWasteland, IcyWasteland, RockyWasteland;

    public Sprite Hills, Mountains;

    public GridLayoutGroup Grid;

    [SerializeField]
    private TextMeshProUGUI _biome, _terrain, _coordinates, _temperature;
    [SerializeField]
    private Button _startButton;

    private void Start()
    {
        DataLibrary.Init();
        GameManager.GenerateNewWorld(); // Later move to another gamestart script
        ResizeGridCells();
        GenerateUI();
    }

    private void ResizeGridCells()
    {
        RectTransform rectTransform = Grid.GetComponent<RectTransform>();

        float cellWidth = (rectTransform.rect.width - Grid.padding.left - Grid.padding.right - Grid.spacing.x * (World.Width - 1)) / World.Width;
        float cellHeight = (rectTransform.rect.height - Grid.padding.top - Grid.padding.bottom - Grid.spacing.y * (World.Height - 1)) / World.Height;

        Grid.cellSize = new Vector2(cellWidth, cellHeight);
    }

    void GenerateUI()
    {
        for (int i = 0; i < World.Width; i++)
        {
            for (int j = 0; j< World.Height; j++)
            {
                var mapTile = Instantiate(TilePrefab, TilesContainer).GetComponent<MapTile>();
                var tile = World.MapTiles[i, j];
                switch (tile.BiomeType)
                {
                    case BiomeTypeEnum.RedWasteland:
                        {
                            mapTile.BiomeType.sprite = RedWasteland;
                            break;
                        }
                        case BiomeTypeEnum.RockyWasteland: 
                        {
                            mapTile.BiomeType.sprite = RockyWasteland;
                            break;
                        }
                    case BiomeTypeEnum.IcyWasteland:
                        {
                            mapTile.BiomeType.sprite = IcyWasteland;
                            break;
                        }
                }

                switch (tile.TerrainType)
                {
                    case TerrainTypeEnum.Plain:
                        mapTile.TerrainType.enabled = false;
                        break;
                    case TerrainTypeEnum.Hills:
                        mapTile.TerrainType.sprite = Hills;
                        break;
                    case TerrainTypeEnum.Mountains:
                        mapTile.TerrainType.sprite = Mountains;
                        break;
                }
                var x = i;
                var y = j;
                mapTile.Button.onClick.AddListener(() => { DisplayTileInfo(tile); });
            }
        }
    }

    void DisplayTileInfo(MapTileInfo info)
    {
        _biome.text = info.BiomeType.ToString();
        _terrain.text = info.TerrainType.ToString();
        _coordinates.text = info.X.ToString() + " | " + info.Y.ToString();
        _temperature.text = $"{info.MinTemperature } - {info.MaxTemperature}";
        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(() => GameManager.GenerateNewWorldTile(info.X,info.Y));
    }
}
