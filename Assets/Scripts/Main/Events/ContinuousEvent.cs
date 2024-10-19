using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Main.Events
{
    public abstract class ContinuousEvent : EventBase
    {
        public int Duration;

        protected abstract int _minDuration { get; }

        protected abstract int _maxDuration { get; }

        public ContinuousEvent()
        {
            Duration = GetRandomDuration();
        }

        private int GetRandomDuration()
        {
            return Random.Range(_minDuration, _maxDuration);
        }
    }
}