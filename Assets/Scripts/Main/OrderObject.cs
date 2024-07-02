using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class OrderObject : MonoBehaviour
    {
        public SelectionMode OrderType;

        public Object Object;

        public Tile Tile;

        public SpriteRenderer OrderIcon, OrderBorders;

        public BoxCollider2D Collider;

        [SerializeField]
        private Sprite _miningSprite, _destructionSprite;

        public void CreateOrder(SelectionMode mode, Tile tile)
        {
            switch(mode)
            {
                case SelectionMode.Mining:
                    {
                        CreateMiningOrder();
                        break;
                    }
                case SelectionMode.Destruction:
                    {
                        CreateDestructionOrder();
                        break;
                    }
            }
            OrderType = mode;
            Tile = tile;
            Object = tile.Object;
        }

        private void CreateMiningOrder()
        {
            OrderIcon.sprite = _miningSprite;
        }

        private void CreateDestructionOrder()
        {
            OrderIcon.sprite = _destructionSprite;
        }

        public void CompleteOrder()
        {
            switch (OrderType)
            {
                case SelectionMode.Mining:
                    {
                        Object.Destroy();
                        break;
                    }
                    case SelectionMode.Destruction:
                    {
                        Object.Destroy();
                        break;
                    }
            }

            Destroy();
        }

        public void Destroy()
        {
            Destroy(this.gameObject);
        }
    }
}