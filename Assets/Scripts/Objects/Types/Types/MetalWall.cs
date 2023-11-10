using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MetalWall : DefaultBuildingType
{
    public override BuildingTypeEnum Type => BuildingTypeEnum.MetalWall;

    public override GameObject Prefab => Engine.Resources.BuildingPrefabs.Wall;

    public override string Name => "Metal Wall";

    public override int Width => 1;

    public override int Height => 1;

    public override ItemsContainer CreateContainer()
    {
        return null;
    }
}
