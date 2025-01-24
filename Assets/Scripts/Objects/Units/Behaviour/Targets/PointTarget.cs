using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public class PointTarget : Target
    {
        public Vector2 FixedPoint { get; }

        public PointTarget(Vector2 point)
        {
            FixedPoint = point;
        }
        public override bool IsValid()
        {
            return true;
        }

        public override Vector2 Point()
        {
            return FixedPoint;
        }
    }
}