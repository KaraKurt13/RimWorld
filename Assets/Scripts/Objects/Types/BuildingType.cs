using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuildingType : IObjectType<BuildingTypeEnum>
{
    public Engine Engine { get; set; }

    public abstract BuildingTypeEnum Type { get; }

    public abstract BuildingInteractionTypeEnum InteractionType { get; }

    public abstract GameObject Prefab { get; }

    public abstract string Name { get; }

    public abstract int Width { get; }

    public abstract int Height { get; }

    public abstract ItemsContainer CreateContainer();
}
