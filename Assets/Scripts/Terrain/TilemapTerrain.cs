using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Tilemaps;
using UnityEngine.UI; // remove

public class TilemapTerrain : MonoBehaviour
{
    public RawImage noise; //temp

    public TextMeshProUGUI persistence, lacunarity; // temp

    [SerializeField]
    private Tilemap _ground, _floor, _walls, _roof, _wires;
    [SerializeField]
    private TilemapCollider2D _wallsCollider;

    public void ToggleWiresLayer() // temp
    {
        _wires.gameObject.SetActive(!_wires.gameObject.activeSelf);
    }

    public Vector3Int WorldToCell(Vector2 worldPosition)
    {
        return _ground.WorldToCell(worldPosition);
    }

    public Vector2 GetCellCenterWorld(Vector3Int cell)
    {
        return _ground.GetCellCenterWorld(cell);
    }

    public void SetWall(int x, int y, TileBase tileBase)
    {
        _walls.SetTile(new Vector3Int(x, y), tileBase);
    }

    public void UpdateWallsCollider()
    {
        _wallsCollider.ProcessTilemapChanges();
    }

    public void SetFloor(int x, int y, TileBase tileBase)
    {
        _floor.SetTile(new Vector3Int(x, y), tileBase);
    }

    public void SetGround(int x, int y, TileBase tileBase)
    {
        _ground.SetTile(new Vector3Int(x, y), tileBase);
    }

    public void SetRoof(int x, int y, TileBase tileBase)
    {
        _roof.SetTile(new Vector3Int(x, y), tileBase);
    }

    public void SetWire(int x, int y, TileBase tileBase)
    {
        _wires.SetTile(new Vector3Int(x, y), tileBase);
    }
}
