using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;

public class Tile
{
    public WorldTile WorldTile;

    public FloorTypeEnum FloorType;

    public Object Object;

    public GrountTypeEnum GroundType;

    public RoofTypeEnum RoofType;

    public TileVisibility Visibility;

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

    public void UpdateVisibility()
    {
        switch (Visibility)
        {
            case TileVisibility.Visible:
                {
                    if (Object != null && Object.Renderer != null)
                    {
                        Object.Renderer.enabled = true;
                    }

                    break;
                }
            case TileVisibility.Fog:
                {
                    if (Object != null && Object.Renderer != null)
                    {
                        if (Object.Tiles.Any(t => t.Visibility == TileVisibility.Visible))
                        {
                            Object.Renderer.enabled = true;
                            break;
                        }

                        Object.Renderer.enabled = false;
                    }

                    break;
                }
        }
        
    }
}
