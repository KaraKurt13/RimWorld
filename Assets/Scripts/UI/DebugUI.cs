using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugUI : MonoBehaviour
{
    public Engine Engine;

    public bool _chunkDisplay = false;

    public GameObject ChunkSelectionBox;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _chunkDisplay = !_chunkDisplay;
        }

        if (_chunkDisplay)
        {
            DisplayChunk();
        }
        else
        {
            ChunkSelectionBox.SetActive(false);
        }
        
    }

    private void DisplayChunk()
    {
        var mousePos = Input.mousePosition;
        mousePos.z = Camera.main.transform.position.z * -1;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);

        if (tile == null) return;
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
}
