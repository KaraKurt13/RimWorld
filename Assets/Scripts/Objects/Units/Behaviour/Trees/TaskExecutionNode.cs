using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class TaskExecutionNode : BehaviourNode
    {
        public override NodeStatus Execute()
        {
            if (!HasTask())
                return NodeStatus.Failure;

            return NodeStatus.Success;
        }

        private bool HasTask()
        {
            return false;
        }
    }
}