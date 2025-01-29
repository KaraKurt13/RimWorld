using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public class PointTarget : Target
    {
        public Vector2 FixedPoint { get; }

        public Tile FixedTile { get; }

        public PointTarget(Vector2 point)
        {
            FixedPoint = point;
            FixedTile = Find.CurrentWorld.GetTile(point); 
        }
        public override bool IsValid()
        {
            return true;
        }

        public override Vector2 Point()
        {
            return FixedPoint;
        }

        public override Tile Tile()
        {
            return FixedTile;
        }
    }
}