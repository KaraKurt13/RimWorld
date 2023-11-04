using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeviceBuildingType : BuildingType
{
    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.Device;
}
