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

        public SelectionMode SelectionMode;

        public GameObject OrderTilePrefab;

        public List<OrderObject> Orders = new();

        private void Update()
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            var mousePos = Input.mousePosition;
            mousePos.z = Camera.main.transform.position.z * -1; // ?????????? WHY?
            var position = Camera.main.ScreenToWorldPoint(mousePos);
            var tile = Engine.CurrentWorld.GetTile(position);
            if (tile != null)
            {
                SelectionInterface.DisplayTileInformation(Engine.CurrentWorld.GetTile(tile.X, tile.Y));
            }

            if (Input.GetMouseButtonDown(0) && tile != null)
            {
                OnClick(tile);
            }
        }

        public void ResetSelectionMode()
        {
            SelectionMode = SelectionMode.None;
        }

        public void SetContstructionMode()
        {
            SelectionMode = SelectionMode.Construction;
        }

        public void SetDestructionMode()
        {
            SelectionMode = SelectionMode.Destruction;
        }

        public void SetMiningMode()
        {
            SelectionMode = SelectionMode.Mining;
        }

        private void OnClick(Tile tile)
        {
            switch (SelectionMode)
            {
                case SelectionMode.None:
                    SelectionInterface.DisplayObjectInformation(tile);
                    break;
                case SelectionMode.Construction:
                    break;
                case SelectionMode.Mining:
                    CreateMiningOrder(tile);
                    break;
                case SelectionMode.Destruction:
                    CreateDestructionOrder(tile);
                    break;
            }
        }

        private void CreateMiningOrder(Tile tile)
        {
            if (tile.RelatedOrder != null || tile.Object == null || tile.Object.ObjectType != ObjectTypeEnum.Wall) return;
            var order = Instantiate(OrderTilePrefab, tile.Center, Quaternion.identity).GetComponent<OrderObject>();
            order.CreateOrder(SelectionMode.Mining);
            tile.RelatedOrder = order;
            Orders.Add(order);
        }

        private void CreateDestructionOrder(Tile tile)
        {
            if (tile.RelatedOrder != null || tile.Object == null || tile.Object.ObjectType != ObjectTypeEnum.Building) return;
            var building = tile.Object;
            var order = Instantiate(OrderTilePrefab, building.Center, Quaternion.identity).GetComponent<OrderObject>();
            order.OrderBorders.size = new Vector3(0.24f * building.Width, 0.24f * building.Height);
            order.CreateOrder(SelectionMode.Destruction);

            var size = new Vector2(Constants.TileSize * building.Width, Constants.TileSize * building.Height);
            order.OrderBorders.size = size;

            float rotation = 0;
            switch (building.Orientation)
            {
                case ObjectOrientationEnum.E:
                    rotation = 0;
                    break;
                case ObjectOrientationEnum.N:
                    rotation = 90f;
                    break;
                case ObjectOrientationEnum.W:
                    rotation = 180f;
                    break;
                case ObjectOrientationEnum.S:
                    rotation = 270f;
                    break;
            }
            order.OrderBorders.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);
            tile.RelatedOrder = order;
            Orders.Add(order);
        }
    }
}