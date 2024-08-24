using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class PowerContainer : Property
    {
        public abstract float Capacity { get; }

        public PowerContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}