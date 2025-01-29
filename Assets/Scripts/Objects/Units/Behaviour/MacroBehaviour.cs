using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public abstract class MacroBehaviour
    {
        public MesoBehaviour CurrentBehaviour { get; private set; }

        public MicroBehaviour MicroBehaviour { get; private set; }

        protected virtual void SwitchToMeso(MesoBehaviour meso)
        {
            if (CurrentBehaviour != null && meso != CurrentBehaviour)
                CurrentBehaviour.Stop();
            CurrentBehaviour = meso;
            MicroBehaviour.Stop();
            meso.Start();
        }
    }
}