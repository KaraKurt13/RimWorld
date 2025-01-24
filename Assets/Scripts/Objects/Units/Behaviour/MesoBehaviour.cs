using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public abstract class MesoBehaviour
    {
        public Unit Unit;

        protected MesoBehaviour(Unit unit)
        {
            Unit = unit;
        }

        public abstract void Start();

        public virtual void Stop()
        {
        }

        public virtual void Finish()
        {

        }

        public abstract void MovementComplete();

        public virtual void MovementFailed()
        {
            Finish();
        }

    }
}