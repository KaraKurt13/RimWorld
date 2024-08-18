using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Main
{
    public class SelectionManager : MonoBehaviour
    {
        public Engine Engine;

        public SelectionInterface SelectionInterface;

        public OrderMode SelectionMode;

        public GameObject OrderTilePrefab;

        private void Update()
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            var mousePos = Input.mousePosition;
            mousePos.z = Camera.main.transform.position.z * -1; // ?????????? WHY?
            var position = Camera.main.ScreenToWorldPoint(mousePos);
            var tile = Engine.CurrentWorld.GetTile(position);
            if (tile != null && tile.Visibility != TileVisibility.Undiscovered)
            {
                SelectionInterface.DisplayTileInformation(Engine.CurrentWorld.GetTile(tile.X, tile.Y));
            }

            if (Input.GetMouseButtonDown(0) && tile != null)
            {
                OnClick(tile);
            }
        }

        public void ResetOrderMode()
        {
            SelectionMode = OrderMode.None;
        }

        public void SetContstructionMode()
        {
            SelectionMode = OrderMode.Construction;
        }

        public void SetDestructionMode()
        {
            SelectionMode = OrderMode.Destruction;
        }

        public void SetMiningMode()
        {
            SelectionMode = OrderMode.Mining;
        }

        private void OnClick(Tile tile)
        {
            if (tile.Visibility == TileVisibility.Undiscovered) return;
            switch (SelectionMode)
            {
                case OrderMode.None:
                    SelectionInterface.DisplayObjectInformation(tile);
                    break;
                case OrderMode.Construction:
                    break;
                case OrderMode.Mining:
                    CreateMiningOrder(tile);
                    break;
                case OrderMode.Destruction:
                    CreateDestructionOrder(tile);
                    break;
            }
        }

        private void CreateMiningOrder(Tile tile)
        {
            if (tile.RelatedOrder != null || tile.Thing == null || tile.Thing.Property.Type != PropertyEnum.MineableResource) return;
            var order = Instantiate(OrderTilePrefab, tile.Center, Quaternion.identity).GetComponent<OrderObject>();
            order.CreateOrder(OrderMode.Mining, tile, Engine);
            tile.RelatedOrder = order;
        }

        private void CreateDestructionOrder(Tile tile)
        {
            if (tile.RelatedOrder != null || tile.Thing == null || tile.Thing.ThingCategory != ThingCategoryEnum.Building || !tile.Thing.Type.IsDestructible) return;
            var building = tile.Thing;
            var order = Instantiate(OrderTilePrefab, building.Center, Quaternion.identity).GetComponent<OrderObject>();
            order.OrderBorders.size = new Vector3(0.24f * building.Width, 0.24f * building.Height);
            order.CreateOrder(OrderMode.Destruction, tile, Engine);

            var size = new Vector2(Constants.TileSize * building.Width, Constants.TileSize * building.Height);
            order.OrderBorders.size = size;
            order.Collider.size = size;

            float rotation = 0;
            switch (building.Orientation)
            {
                case ThingOrientation.E:
                    rotation = 0;
                    break;
                case ThingOrientation.N:
                    rotation = 90f;
                    break;
                case ThingOrientation.W:
                    rotation = 180f;
                    break;
                case ThingOrientation.S:
                    rotation = 270f;
                    break;
            }
            order.OrderBorders.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);
            tile.RelatedOrder = order;
        }
    }
}