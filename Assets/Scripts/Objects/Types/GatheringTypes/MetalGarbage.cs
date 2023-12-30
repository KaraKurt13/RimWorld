using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MetalGarbage : GatheringObjectType
{
    public override GameObject Prefab => Engine.Resources.GatheringObjectPrefabs.MetalGarbage;

    public override string Name => "Metal garbage";

    public override int Width => 1;

    public override int Height => 1;

    public override List<ItemDrop> Drop { get; set; }

    public override GatheringObjectTypeEnum Type => GatheringObjectTypeEnum.MetalGarbage;

    public MetalGarbage()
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
