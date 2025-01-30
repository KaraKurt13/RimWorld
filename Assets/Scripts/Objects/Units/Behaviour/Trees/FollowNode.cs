using Assets.Scripts.Main;
using Assets.Scripts.Objects.Units.Behaviour.Targets;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class FollowNode : BehaviourNode
    {
        private Target _target;

        private Unit _unit;

        private int _ticksBeforeMovementCheck;

        private float _followDistance;

        public FollowNode(Unit unit, Target followTarget, float followDistance)
        {
            _ticksBeforeMovementCheck = TimeController.SecondsToTicks(2f);
            _target = followTarget;
            _unit = unit;
            _followDistance = followDistance;
            //_ticksBeforeMovementCheck = (int)(distance / speed * Engine.TicksPerSecond);
        }

        public override NodeStatus Execute()
        {
            if (!_target.IsValid())
                return NodeStatus.Failure;

            if (_target.Distance(_unit.GetPosition()) <= _followDistance)
            {
                _unit.Agent.ResetPath();
                return NodeStatus.Success;
            }

            _ticksBeforeMovementCheck--;

            if (_ticksBeforeMovementCheck <= 0)
            {
                _unit.Agent.SetDestination(_target.Point());
                _ticksBeforeMovementCheck = TimeController.SecondsToTicks(2f);
            }

            return NodeStatus.Running;
        }
    }
}