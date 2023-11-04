using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DefaultBuildingType : BuildingType
{
    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.None;
}
