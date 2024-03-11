using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigMetalGarbage : GatheringObjectType
{
    public override GameObject Prefab => Engine.Resources.GatheringObjectPrefabs.BigMetalGarbage;

    public override string Name => "Metal garbage";

    public override int Width => 3;

    public override int Height => 2;

public override List<ItemDrop> Drop { get; set; }

public override GatheringObjectTypeEnum Type => GatheringObjectTypeEnum.BigMetalGarbage;

public BigMetalGarbage()
{
    InitDrop();
}

public override void InitDrop() // add to xml file later
{
    Drop = new List<ItemDrop>();
    var metalDrop = new ItemDrop
    {
        Type = ItemTypeEnum.Metal,
        MinAmount = 1,
        MaxAmount = 3,
        DropChance = 1f,
    };
    var compDrop = new ItemDrop
    {
        Type = ItemTypeEnum.BasicComponent,
        MinAmount = 1,
        MaxAmount = 1,
        DropChance = 0.5f,
    };
    Drop.Add(metalDrop);
    Drop.Add(compDrop);
}
}