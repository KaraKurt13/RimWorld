using Assets.Scripts.Objects.Units.Behaviour.Targets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public abstract class BehaviourNode
    {
        public Target Target;

        public abstract NodeStatus Execute();

        public virtual void OnStart()
        {
        }

        public virtual void OnEnd()
        { 
        }
    }

    public class Sequence : BehaviourNode
    {
        private readonly List<BehaviourNode> _nodes;

        public Sequence(List<BehaviourNode> nodes)
        {
            _nodes = nodes;
        }

        public override NodeStatus Execute()
        {
            foreach (var node in _nodes)
            {
                var status = node.Execute();
                if (status != NodeStatus.Success)
                    return status;
            }
            return NodeStatus.Success;
        }
    }

    public class Selector : BehaviourNode
    {
        private readonly List<BehaviourNode> _nodes;

        public Selector(List<BehaviourNode> nodes)
        {
            _nodes = nodes;
        }

        public override NodeStatus Execute()
        {
            foreach (var node in _nodes)
            {
                var status = node.Execute();
                if (status != NodeStatus.Failure)
                    return status;
            }
            return NodeStatus.Failure;
        }
    }

    public enum NodeStatus
    {
        Success,
        Failure,
        Running
    }
}