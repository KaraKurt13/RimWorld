using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class PowerGenerator : Property
    {
        public abstract void GenerationTick();

        protected PowerGenerator(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}