using Assets.Scripts.Terrain;
using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugUI : MonoBehaviour
{
    public Engine Engine;

    public bool _chunkDisplay = false, _roomDisplay = false;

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

        var mousePos = Input.mousePosition;
        mousePos.z = Camera.main.transform.position.z * -1;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);

        if (tile == null) return;

        if (_chunkDisplay) DisplayChunk(tile);
        else ChunkSelectionBox.SetActive(false);

        if (_roomDisplay) DisplayRoom(tile);
        else ClearRoomSelection();
        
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
        var room = tile.RelatedRoom;
        if (room == null) return;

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

    private void ClearRoomSelection()
    {
        foreach (Transform tile in RoomSelection)
        {
            Destroy(tile.gameObject);
        }
    }
}
