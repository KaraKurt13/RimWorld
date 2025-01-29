using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public class UnitTarget : Target
    {
        public Unit Unit { get; }

        public UnitTarget(Unit unit)
        {
            Unit = unit;
        }
        public override bool IsValid()
        {
            return Unit.IsAlive;
        }

        public override Vector2 Point()
        {
            return Unit.GetPosition();
        }

        public override Tile Tile()
        {
            return Unit.CurrentTile;
        }
    }
}