using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public class ThingTarget : Target
    {
        public Thing TargetThing { get; }

        public ThingTarget(Thing thing)
        {
            TargetThing = thing;
        }
        public override bool IsValid()
        {
            return TargetThing != null;
        }

        public override Vector2 Point()
        {
            return TargetThing.Center;
        }

        public override Tile Tile()
        {
            return TargetThing.Tiles.First();
        }
    }
}