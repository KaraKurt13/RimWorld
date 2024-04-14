using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Computer : BuildingType
{
    public override BuildingTypeEnum Type => BuildingTypeEnum.Computer;

    public override GameObject Prefab => DataLibrary.BuildingPrefabs[Type];

    public override string Name => "Computer";

    public override int Width => 2;

    public override int Height => 1;

    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.Device;
}
