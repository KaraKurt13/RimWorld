using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ContainerBuildingType : BuildingType
{
    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.Container;

    public abstract int Size { get; }

    public abstract ItemsContainer Container { get; }
}
