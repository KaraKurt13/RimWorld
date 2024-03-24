using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockWall : BuildingType
{
    public override BuildingTypeEnum Type => BuildingTypeEnum.RockWall;

    public override GameObject Prefab => Engine.Resources.BuildingPrefabs.Wall;

    public override string Name => "Rock Wall";

    public override int Width => 1;

    public override int Height => 1;

    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.None;
}
