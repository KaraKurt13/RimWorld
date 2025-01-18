using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TypedThing: Thing
{
    public virtual IThingType Type { get; set; }
}

public abstract class TypedThing<T> : TypedThing where T : IThingType
{
    public T SpecificType { get; set; }

    public override IThingType Type => SpecificType;
}
