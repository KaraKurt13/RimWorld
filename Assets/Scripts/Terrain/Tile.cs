using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Tile
{
    public WallTypeEnum WallType; //Change to wall object later

    public FloorTypeEnum FloorType;

    public GrountTypeEnum GroundType;

    public RoofTypeEnum RoofType;

    public int X, Y;

    public Vector2 Center;

    public bool HasBuilding() // Later add check for objects 
    {
        if (WallType != WallTypeEnum.None)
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
