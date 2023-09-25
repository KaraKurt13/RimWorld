using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Tile
{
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
}
