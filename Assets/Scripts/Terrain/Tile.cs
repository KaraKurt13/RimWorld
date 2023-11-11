using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Tile
{
    public WorldTile WorldTile;

    public FloorTypeEnum FloorType;

    public Object Object;

    public GrountTypeEnum GroundType;

    public RoofTypeEnum RoofType;

    public int X, Y;

    public Vector2 Center;

    public bool HasBuilding() // Later add check for objects 
    {
        if (Object != null)
        {
            return true;
        }

        return false;
    }

    public bool HasFloor()
    {
        if(FloorType != FloorTypeEnum.None)
        {
            return true;
        }

        return false;
    }

    public IEnumerable<Tile> GetNeighbours()
    {
        int[] rowOffsets = { -1, 1, 0, 0, -1, -1, 1, 1 };
        int[] colOffsets = { 0, 0, -1, 1, -1, 1, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = X + rowOffsets[i];
            int newCol = Y + colOffsets[i];
            var neighbour = WorldTile.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                yield return neighbour; 
            }
        }
    }

    public void UpdateVision()
    {

    }
}
