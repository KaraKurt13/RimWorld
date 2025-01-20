using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Main.Weather;
using Assets.Scripts.Objects;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugUI : MonoBehaviour
{
    public Engine Engine;

    public GameObject DebugWindow;

    public Button ChunkDisplay, RoomDisplay, OxygenDisplay, WiresDisplay, Destruction, WallConstruction, WiresConstruction, WiresDestruction;

    public Button Fog, Rain, Snow, Sunny;

    public Button PlusTenAgression, MinusTenAgression;
    public TextMeshProUGUI AgressLevel, AgressValue;

    public GameObject WiresLayer;

    public bool _chunkDisplay = false, _roomDisplay = false, _objectDestruction = false, _wallConstruction = false, _oxygen = false
        , _wiresConstruction = false, _wiresDestruction = false;

    public GameObject ChunkSelectionBox;

    public Transform RoomSelection, OxygenTiles;

    public GameObject RoomWallSelectionPrefab, RoomTileSelectionPrefab, OxygenPrefab;

    public TextMeshProUGUI DebugText;

    private void Start()
    {
        ChunkDisplay.GetComponent<Image>().color = Color.red;
        RoomDisplay.GetComponent<Image>().color = Color.red;
        WiresDisplay.GetComponent<Image>().color = Color.red;
        OxygenDisplay.GetComponent<Image>().color = Color.red;
        WallConstruction.GetComponent<Image>().color = Color.red;
        Destruction.GetComponent<Image>().color = Color.red;
        WiresDisplay.GetComponent<Image>().color = Color.red;
        WiresConstruction.GetComponent<Image>().color = Color.red;
        WiresDestruction.GetComponent<Image>().color = Color.red;
        Fog.onClick.AddListener(() => Find.WeatherSystem.SetWeather(WeatherTypeEnum.Fog));
        Rain.onClick.AddListener(() => Find.WeatherSystem.SetWeather(WeatherTypeEnum.Rain));
        Snow.onClick.AddListener(() => Find.WeatherSystem.SetWeather(WeatherTypeEnum.Snow));
        Sunny.onClick.AddListener(() => Find.WeatherSystem.SetWeather(WeatherTypeEnum.Sunny));
        PlusTenAgression.onClick.AddListener(() => Find.AIAgressionController.IncreaseAgressionLevel(10));
        MinusTenAgression.onClick.AddListener(() => Find.AIAgressionController.DecreaseAgressionLevel(10));
    }

    public void ToggleDebugWindow()
    {
        DebugWindow.SetActive(!DebugWindow.activeSelf);
    }

    public void ToggleChunks()
    {
        ChunkSelectionBox.SetActive(!ChunkSelectionBox.activeSelf);
        ChunkDisplay.GetComponent<Image>().color = ChunkSelectionBox.activeSelf ? Color.green : Color.red;
    }

    public void ToggleRooms()
    {
        RoomSelection.gameObject.SetActive(!RoomSelection.gameObject.activeSelf);
        RoomDisplay.GetComponent<Image>().color = RoomSelection.gameObject.activeSelf ? Color.green : Color.red;
    }

    public void ToggleOxygen()
    {
        OxygenTiles.gameObject.SetActive(!OxygenTiles.gameObject.activeSelf);
        OxygenDisplay.GetComponent<Image>().color = OxygenTiles.gameObject.activeSelf ? Color.green : Color.red;
    }

    public void ToggleWires()
    {
        WiresLayer.gameObject.SetActive(!WiresLayer.gameObject.activeSelf);
        WiresDisplay.GetComponent<Image>().color = WiresLayer.gameObject.activeSelf ? Color.green : Color.red;
    }

    public void ToggleWallConstruction()
    {
        _wallConstruction = !_wallConstruction;
        WallConstruction.GetComponent<Image>().color = _wallConstruction ? Color.green : Color.red;
    }

    public void ToggleObjectDestruction()
    {
        _objectDestruction = !_objectDestruction;
        Destruction.GetComponent<Image>().color = _objectDestruction ? Color.green : Color.red;
    }

    public void ToggleWireBuilding()
    {
        _wiresConstruction = !_wiresConstruction;
        WiresConstruction.GetComponent<Image>().color = _wiresConstruction ? Color.green : Color.red;
    }

    public void ToggleWireDestruction()
    {
        _wiresDestruction = !_wiresDestruction;
        WiresDestruction.GetComponent<Image>().color = _wiresDestruction ? Color.green : Color.red;
    }

    private void Update()
    {
        DebugText.text = $"Next event: {Find.EventSystem.TicksForNextEvent / TimeController.TicksPerSecond} sec.";
        var mousePos = Input.mousePosition;
        mousePos.z = Camera.main.transform.position.z * -1;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);

        if (tile == null) return;

        DisplayChunk(tile);
        DisplayRoom(tile);
        DisplayOxygen(tile);
        
        if (Input.GetMouseButtonDown(0))
        {
            if (_wallConstruction) BuildWall(tile);
            if (_wiresConstruction) BuildWire(tile);
            if (_wiresDestruction) DestroyWire(tile);
            if (_objectDestruction) DestroyObject(tile.Building);
        }

        AgressLevel.text = $"Level: {Find.AIAgressionController.CurrentAggressionLevel}";
        AgressValue.text = $"Value: {Find.AIAgressionController.AggressionValue}";
    }

    private void DisplayChunk(Tile tile)
    {
        if (!ChunkSelectionBox.activeSelf) return;
        var chunk = tile.Chunk;
        var buildingCenter = new Vector2();

        foreach (var t in chunk.Tiles)
        {
            buildingCenter.x += t.Center.x;
            buildingCenter.y += t.Center.y;
        }

        buildingCenter = buildingCenter / chunk.Tiles.Count;

        ChunkSelectionBox.transform.position = buildingCenter;
        var size = new Vector2(Constants.TileSize * chunk.Width, Constants.TileSize * chunk.Height);
        ChunkSelectionBox.GetComponent<SpriteRenderer>().size = size;
        ChunkSelectionBox.SetActive(true);
    }

    private void DisplayRoom(Tile tile)
    {
        ClearRoomSelection();
        if (!RoomSelection.gameObject.activeSelf) return;
        var rooms = tile.GetRelatedRooms();
        if (rooms.Count() == 0) return;

        foreach (var room in rooms)
        {
            foreach (var roomTile in room.GetSpaceTiles())
            {
                var pos = roomTile.Center;
                Instantiate(RoomTileSelectionPrefab, pos, Quaternion.identity, RoomSelection);
            }

            foreach (var boundaryTile in room.GetBoundaryTiles())
            {
                var pos = boundaryTile.Center;
                Instantiate(RoomWallSelectionPrefab, pos, Quaternion.identity, RoomSelection);
            }
        }
    }

    private void ClearRoomSelection()
    {
        foreach (Transform tile in RoomSelection)
        {
            Destroy(tile.gameObject);
        }
    }

    private void DestroyObject(Thing obj)
    {
        if (obj == null) return;
        obj.Destroy();
    }

    private void BuildWall(Tile tile)
    {
        Engine.CreateWall(tile, BuildingTypeEnum.MetalWall);
        tile.UpdateTileDueToObject();
    }

    private void BuildWire(Tile tile)
    {
        Engine.CreateWire(tile, true);
        tile.UpdateTileDueToObject();
    }

    private void DestroyWire(Tile tile)
    {
        if (tile.Wire == null) return;
        tile.Wire.Destroy();
    }

    private void DisplayOxygen(Tile tile)
    {
        ClearOxygen();
        if (!OxygenTiles.gameObject.activeSelf) return;

        if (tile.RelatedRoom == null) return;
        var tiles = tile.RelatedRoom.GetSpaceTiles().Union(tile.RelatedRoom.GetBoundaryTiles().Where(t => t.GetOxygenConductivityValue() > 0));

        foreach (var t in tiles)
        {
            var pos = t.Center;
            var img = Instantiate(OxygenPrefab, pos, Quaternion.identity, OxygenTiles).GetComponent<SpriteRenderer>();
            var color = img.color;
            color.a = t.OxygenValue;
            img.color = color;
        }
    }

    private void ClearOxygen()
    {
        foreach (Transform ox in OxygenTiles)
        {
            Destroy(ox.gameObject);
        }
    }
}
