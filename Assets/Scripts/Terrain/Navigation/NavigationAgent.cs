using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain.Navigation
{
    public class NavigationAgent : MonoBehaviour
    {
        public float Speed;

        public float Radius;

        private Vector2 _destination;

        private NavigationManager _navManager;

        private float _speedPerTick;

        private void Start()
        {
            _navManager = NavigationManager.Instance;
            _speedPerTick = Speed / TimeController.TicksPerSecond;
        }

        private void FixedUpdate()
        {
            
        }

        public void SetDestination(Vector2 destination)
        {
            var position = transform.position;
            var path = _navManager.FindPath(position, destination);

            for (int i = 1; i < path.Count; i++)
            {
                Debug.DrawLine(path[i - 1], path[i], Color.red, 5f);
            }
        }

        public void ResetPath()
        {
        }
    }
}