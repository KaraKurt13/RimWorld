using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Infrastructure
{
    public abstract class OccupyingThing: TypedThing<IThingType>
    {
        //public abstract IThingType Type { get; }
    }

    public abstract class OccupyingThing<T> : OccupyingThing where T : IThingType
    {
        //public T SpecificType { get; set; }

        //public override IThingType Type => SpecificType;
    }
}