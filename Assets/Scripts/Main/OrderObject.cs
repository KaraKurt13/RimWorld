using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class OrderObject : MonoBehaviour
    {
        public SelectionMode OrderType;

        public Object Object;

        public SpriteRenderer OrderIcon, OrderBorders;

        [SerializeField]
        private Sprite _miningSprite, _destructionSprite;

        public void CreateOrder(SelectionMode mode)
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
                        break;
                    }
                    case SelectionMode.Destruction:
                    {
                        break;
                    }
            }
        }
    }
}