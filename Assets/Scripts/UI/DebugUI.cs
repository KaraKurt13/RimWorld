using Assets.Scripts.Objects;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugUI : MonoBehaviour
{
    public Engine Engine;

    public bool _chunkDisplay = false, _roomDisplay = false, _objectDestruction = false, _building = false, _oxygen = false
        , _wires = false, _wiresDestruction = false;

    public GameObject ChunkSelectionBox;

    public Transform RoomSelection, OxygenTiles;

    public GameObject RoomWallSelectionPrefab, RoomTileSelectionPrefab, OxygenPrefab;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) Engine.Terrain.ToggleWiresLayer();
        if (Input.GetKeyDown(KeyCode.T)) _wires = !_wires;
        if (Input.GetKeyDown(KeyCode.Q)) _wiresDestruction = !_wiresDestruction;


        if (Input.GetKeyDown(KeyCode.C))
        {
            _chunkDisplay = !_chunkDisplay;
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            _roomDisplay = !_roomDisplay;
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            _objectDestruction = !_objectDestruction;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            _building = !_building;
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            _oxygen = !_oxygen;
        }

        var mousePos = Input.mousePosition;
        mousePos.z = Camera.main.transform.position.z * -1;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);

        if (tile == null) return;

        if (_chunkDisplay) DisplayChunk(tile);
        else ChunkSelectionBox.SetActive(false);

        if (_roomDisplay) DisplayRoom(tile);
        else ClearRoomSelection();

        if (_building && Input.GetMouseButtonDown(0))
            BuildWall(tile);

        if (_wires && Input.GetMouseButtonDown(0))
            BuildWire(tile);

        if (_wiresDestruction && Input.GetMouseButtonDown(0))
            DestroyWire(tile);


        if (_objectDestruction && Input.GetMouseButtonDown(0))
            DestroyObject(tile.Thing);

        if (_oxygen) DisplayOxygen(tile);
        else ClearOxygen();
    }

    private void DisplayChunk(Tile tile)
    {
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
        Engine.CreateWall(tile, ThingTypeEnum.MetalWall);
        tile.UpdateTileDueToObject();
    }

    private void BuildWire(Tile tile)
    {
        Engine.CreateWire(tile);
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
