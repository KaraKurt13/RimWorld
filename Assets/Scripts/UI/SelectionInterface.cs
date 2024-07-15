using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Experimental.AI;
using Unity.VisualScripting;

namespace Assets.Scripts.UI
{
    public class SelectionInterface : MonoBehaviour
    {
        public InterfaceController InterfaceController;

        public TileInformationUI TileInformation;

        public SelectionBox SelectionBox;

        public void DisplayTileInformation(Tile tile)
        {
            if (tile.HasObject())
            {
                TileInformation.BuildingTileText.gameObject.SetActive(true);
                TileInformation.BuildingTileText.text = tile.Thing.Name;
            }
            else
            {
                TileInformation.BuildingTileText.gameObject.SetActive(false);
            }

            if (tile.HasFloor())
            {
                TileInformation.GroundTileText.text = tile.FloorType.ToString() + " floor";
            }
            else
            {
                TileInformation.GroundTileText.text = tile.GroundType.ToString() + " ground";
            }

            TileInformation.TileCoordinatesText.text = "X:" + tile.X + " | Y:" + tile.Y;
        }

        public void DisplayObjectInformation(Tile tile)
        {
            if (tile.Thing == null)
            {
                SelectionBox.gameObject.SetActive(false);
                return;
            }

            SelectionBox.gameObject.SetActive(true);
            SetSelectionBox(tile.Thing.Center, tile.Thing.Width, tile.Thing.Height, tile.Thing.Orientation);
        }

        private void SetSelectionBox(Vector2 center, int width, int height, ThingOrientation orientation)
        {
            SelectionBox.Transform.position = center;
            var size = new Vector2(Constants.TileSize * width, Constants.TileSize * height);
            SelectionBox.SpriteRenderer.size = size;

            float rotation = 0;
            switch (orientation)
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
            SelectionBox.gameObject.transform.localEulerAngles = new Vector3(0, 0, rotation);
        }
    }
}