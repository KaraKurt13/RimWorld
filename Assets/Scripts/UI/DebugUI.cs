using Assets.Scripts.Terrain;
using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugUI : MonoBehaviour
{
    public Engine Engine;

    public bool _chunkDisplay = false, _roomDisplay = false, _objectDestruction = false, _building = false;

    public GameObject ChunkSelectionBox;

    public Transform RoomSelection;

    public GameObject RoomWallSelectionPrefab, RoomTileSelectionPrefab;

    private void Update()
    {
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

        if (_objectDestruction && Input.GetMouseButtonDown(0))
            DestroyObject(tile.Object);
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
        var rooms = tile.RelatedRooms;
        if (rooms.Count == 0) return;

        foreach (var room in rooms)
        {
            foreach (var roomTile in room.Tiles)
            {
                var pos = roomTile.Center;
                Instantiate(RoomTileSelectionPrefab, pos, Quaternion.identity, RoomSelection);
            }

            foreach (var boundaryTile in room.Boundaries)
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

    private void DestroyObject(Object obj)
    {
        if (obj == null) return;
        obj.Destroy();
    }

    private void BuildWall(Tile tile)
    {
        Engine.CreateWall(tile, BuildingTypeEnum.MetalWall);
        if (tile.RelatedRooms.Count != 0)
        {
            foreach (var room in tile.RelatedRooms)
            {
                room.UpdateDueToTileChange(tile);
            }
        }
    }
}
