using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour
{
    public class BehaviourTree
    {
        private BehaviourNode _rootNode;

        public BehaviourTree(BehaviourNode node)
        {
            _rootNode = node;
        }

        public void Tick()
        {
            _rootNode.Execute();
        }
    }
}