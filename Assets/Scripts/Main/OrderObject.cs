using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class OrderObject : MonoBehaviour
    {
        public Engine Engine;

        public OrderMode OrderType;

        public Thing Object;

        public Tile Tile;

        public SpriteRenderer OrderIcon, OrderBorders;

        public BoxCollider2D Collider;

        [SerializeField]
        private Sprite _miningSprite, _destructionSprite;

        public void CreateOrder(OrderMode mode, Tile tile, Engine engine)
        {
            switch(mode)
            {
                case OrderMode.Mining:
                    {
                        CreateMiningOrder();
                        break;
                    }
                case OrderMode.Destruction:
                    {
                        CreateDestructionOrder();
                        break;
                    }
            }
            Engine = engine;
            OrderType = mode;
            Tile = tile;
            Object = tile.Thing;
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
                case OrderMode.Mining:
                    {
                        var prop = Object.Properties[PropertyTypeEnum.MineableResource] as MineableResource;
                        foreach (var item in prop.ItemDrop)
                        {
                            var itemDropped = MathHelper.GetChance(item.DropChance);
                            if (itemDropped)
                            {
                                var amount = Random.Range(item.MinAmount, item.MaxAmount + 1);
                                var tile = Object.Tiles.First();
                                if (tile.Thing != null)
                                {
                                    var newDropTile = tile.GetClosestEmptyTile();
                                    Engine.CreateDroppedItem(item.Type, amount, newDropTile);
                                }
                                else
                                {
                                    Engine.CreateDroppedItem(item.Type, amount, tile);
                                }

                            }
                        }
                        Object.Destroy();
                        break;
                    }
                    case OrderMode.Destruction:
                    {
                        Object.Destroy();
                        break;
                    }
            }

            Destroy();
            Engine.VisionController.UpdatePlayerVision();
        }

        public void Destroy()
        {
            Collider.enabled = false;
            Destroy(this.gameObject);
        }
    }
}