using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FluidContainerBuildingType : BuildingType
{
    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.FluidContainer;
}
