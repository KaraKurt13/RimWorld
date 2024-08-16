using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class DoorProperty : Property
    {
        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Door;

        protected DoorProperty(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}