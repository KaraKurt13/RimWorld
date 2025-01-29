using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public abstract class Target
    {
        public abstract Vector2 Point();

        public virtual float Distance(Vector2 from) { return Vector2.Distance(Point(), from); } 

        public abstract bool IsValid();

        public abstract Tile Tile();
    }
}