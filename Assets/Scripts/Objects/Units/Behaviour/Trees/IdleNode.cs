using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class IdleNode : BehaviourNode
    {
        private int _idleTicks, _maxIdleTicks, _minIdleTicks;

        private bool _isStarted = false;

        public IdleNode(float minTime, float maxTime)
        {
            _maxIdleTicks = TimeController.SecondsToTicks(minTime);
            _maxIdleTicks = TimeController.SecondsToTicks(maxTime);
            SetRandomIdleTime();
        }

        public override NodeStatus Execute()
        {
            if (!_isStarted)
            {
                OnStart();
            }

            _idleTicks--;
            if (_idleTicks <= 0)
            {
                OnEnd();
                return NodeStatus.Success;
            }

            return NodeStatus.Running;
        }


        public override void OnStart()
        {
            _isStarted = true;
            SetRandomIdleTime();
            Debug.Log("Idle start");
        }

        public override void OnEnd()
        {
            _isStarted = false;
            Debug.Log("Idle end");
        }

        private void SetRandomIdleTime()
        {
            _idleTicks = Random.Range(_minIdleTicks, _maxIdleTicks);
        }
    }
}