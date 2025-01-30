using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Objects.Units.Behaviour;
using Assets.Scripts.Objects.Units.Behaviour.Targets;
using Assets.Scripts.Terrain.Navigation;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Assets.Scripts.Objects.Units
{
    public class Unit : MonoBehaviour
    {
        public Engine Engine;

        public SpriteRenderer Renderer;

        public BoxCollider2D HitBoxCollider;

        public float MovementSpeed { get; set; }

        public Tile CurrentTile { get; private set; }

        public NavigationAgent Agent;

        public MicroBehaviour MicroBehaviour;

        public BehaviourTree BehaviourTree;

        public bool IsAlive = true;

        private void Start()
        {
            Engine = Find.Engine;
            MovementSpeed = 5f / TimeController.TicksPerSecond;
            var player = Find.Player;
            //Agent.SetDestination(player.transform.position);
            var world = Find.CurrentWorld;
            var tile = world.GetTile(transform.position);
            var idleNode = new IdleNode(3f, 5f);
            var patrolNode = new PatrolNode(this, new PointTarget(transform.position), 5);
            var followNode = new FollowNode(this, new PlayerTarget(), 0.6f);

            BehaviourTree = new BehaviourTree(
                followNode
                /*new Sequence(new List<BehaviourNode> // Patrol
                {
                    idleNode,
                    patrolNode
                })*/);
        }

        public Vector2 GetPosition()
        {
            return transform.position;
        }

        public void Die()
        {
            IsAlive = false;
            HitBoxCollider.enabled = false;
        }

        private void DetachFromGame()
        {

        }

        private void FixedUpdate()
        {
            BehaviourTree.Tick();
            // MicroBehaviour.Tick();
        }
    }
}