using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GatheringObjectType : IObjectType<GatheringObjectTypeEnum>
{
    public Engine Engine { get; set; }

    public abstract GatheringObjectTypeEnum Type { get; }

    public abstract GameObject Prefab { get; }

    public abstract string Name { get; }

    public abstract int Width { get; }

    public abstract int Height { get; }

    public abstract List<ItemDrop> Drop { get; set; }

    public abstract void InitDrop();
}

