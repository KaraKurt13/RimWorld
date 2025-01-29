using Assets.Scripts.Helpers;
using Assets.Scripts.Objects.Units.Behaviour.Targets;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class PatrolNode : BehaviourNode
    {
        private bool _isStarted = false;

        private Target _patrolTarget;

        private int _patrolRadius;

        private PointTarget _pointTarget;

        private Unit _unit;

        /// <summary>
        /// Uses for unit to walk around certain target
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="patrolTarget"></param>
        /// <param name="patrolRadius"></param>
        public PatrolNode(Unit unit, Target patrolTarget, int patrolRadius)
        {
            _patrolTarget = patrolTarget;
            _patrolRadius = patrolRadius;
            _unit = unit;
        }

        public override NodeStatus Execute()
        {
            if (!_isStarted)
                OnStart();

            if (!_patrolTarget.IsValid())
            {
                OnEnd();
                return NodeStatus.Failure;
            }

            if (_pointTarget.Distance(_unit.GetPosition()) < 0.01)
            {
                OnEnd();
                return NodeStatus.Success;
            }

            return NodeStatus.Running;
        }

        public override void OnStart()
        {
            _isStarted = true;
            SetRandomPatrolTarget();
            Debug.Log("Patrol start");   
        }

        public override void OnEnd()
        {
            _isStarted = false;
            _unit.Agent.ResetPath();
            Debug.Log("Patrol end");
        }

        private void SetRandomPatrolTarget()
        {
            // temp
            var tile = Find.CurrentWorld.GetTilesCircle(_patrolTarget.Tile(), _patrolRadius).Where(t => t.IsWalkable()).ToList().Random();
            _pointTarget = new PointTarget(tile.Center);
            _unit.Agent.SetDestination(_pointTarget.Point());
        }
    }
}