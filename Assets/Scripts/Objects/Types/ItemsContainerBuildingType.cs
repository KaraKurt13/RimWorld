using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ItemsContainerBuildingType : BuildingType
{
    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.ItemsContainer;

    public abstract int Size { get; }
}
