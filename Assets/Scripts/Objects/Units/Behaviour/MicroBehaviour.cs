using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class MicroBehaviour
    {
        public Engine Engine { get; }

        public Unit Unit { get; }

        public MicroBehaviourStateEnum MicroState { get; private set; }

        public MicroBehaviour(Unit unit)
        {
            Engine = unit.Engine;
            Unit = unit;
        }

        private int _ticksBeforeMovementCheck;

        public void Stop()
        {

        }

        public void Tick()
        {

        }

        public void SendToTarget(Vector2 target, float range)
        {
            MicroState = MicroBehaviourStateEnum.Approach;
        }

        private void UpdateMovement()
        {
            // _ticksBeforeMovementCheck = (int)(distance / speed * Engine.TicksPerSecond);
        }

        private void OnMovementComplete()
        {

        }
    }
}