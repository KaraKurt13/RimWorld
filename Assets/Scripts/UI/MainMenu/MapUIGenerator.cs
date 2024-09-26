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

    public Sprite RedWasteland, IcyWasteland, RockyWasteland;

    public GridLayoutGroup Grid;

    [SerializeField]
    private TextMeshProUGUI _biome, _terrain, _coordinates;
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
                var tile = Instantiate(TilePrefab, TilesContainer);
                switch (World.MapTiles[i, j].BiomeType)
                {
                    case BiomeTypeEnum.RedWasteland:
                        {
                            tile.GetComponent<Image>().sprite = RedWasteland;
                            break;
                        }
                        case BiomeTypeEnum.RockyWasteland: 
                        {
                            tile.GetComponent<Image>().sprite = RockyWasteland;
                            break;
                        }
                    case BiomeTypeEnum.IcyWasteland:
                        {
                            tile.GetComponent<Image>().sprite = IcyWasteland;
                            break;
                        }
                }
                var x = i;
                var y = j;
                tile.GetComponent<Button>().onClick.AddListener(() => { DisplayTileInfo(World.MapTiles[x, y]); });  
            }
        }
    }

    void DisplayTileInfo(MapTileInfo info)
    {
        _biome.text = info.BiomeType.ToString();
        _terrain.text = info.TerrainType.ToString();
        _coordinates.text = info.X.ToString() + " | " + info.Y.ToString();
        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(() => GameManager.GenerateNewWorldTile(info.X,info.Y));
    }
}
