using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Storage : ItemsContainerBuildingType
{
    public override BuildingTypeEnum Type => BuildingTypeEnum.Storage;

    public override GameObject Prefab => Engine.Resources.BuildingPrefabs.Storage;

    public override string Name => "Storage";

    public override int Width => 1;

    public override int Height => 1;

    public override int Size => 16;

    public override ItemsContainer CreateContainer()
    {
        var container = new ItemsContainer(Size);
        container.Add(ItemTypeEnum.Stone, 4);
        return container;
    }
}
