using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Storage : BuildingType, IItemsContainer
{
    public override BuildingTypeEnum Type => BuildingTypeEnum.Storage;

    public override GameObject Prefab => Engine.Resources.BuildingPrefabs.Storage;

    public override string Name => "Storage";

    public override int Width => 1;

    public override int Height => 1;

    public override BuildingInteractionTypeEnum InteractionType => BuildingInteractionTypeEnum.ItemsContainer;

    public ItemsContainer CreateItemsContainer()
    {
        return new ItemsContainer(16);
    }
}
