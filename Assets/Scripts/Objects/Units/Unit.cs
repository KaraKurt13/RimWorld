using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units
{
    public class Unit : MonoBehaviour
    {
        public Engine Engine;

        public SpriteRenderer Renderer;

        public BoxCollider2D HitBoxCollider;

        private void Start()
        {
            Engine = Find.Engine;
        }

        public void Die()
        {
            HitBoxCollider.enabled = false;
        }

        private void DetachFromGame()
        {

        }
    }
}