using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class SelectionInterface : MonoBehaviour
    {
        public InterfaceController InterfaceController;

        public TileInformationUI TileInformation;

        public SelectionBox SelectionBox;

        private Thing _selectedThing;

        public void DisplayTileInformation(Tile tile)
        {
            if (tile.HasObject())
            {
                TileInformation.BuildingTileText.gameObject.SetActive(true);
                TileInformation.BuildingTileText.text = tile.Building.Type.Name;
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

            var targetTemperature = tile.RelatedRoom?.TemperatureZone.TargetTemperature
                        ?? Find.TemperatureSystem.TargetTemperature;
            TileInformation.TemperatureText.text = $"{tile.Temperature} -> {targetTemperature}";
            TileInformation.TileCoordinatesText.text = "X:" + tile.X + " | Y:" + tile.Y;
        }

        public void DisplayObjectInformation(Tile tile)
        {
            if (tile.Building == null)
            {
                if (_selectedThing != null) _selectedThing.IsSelected = false;
                SelectionBox.gameObject.SetActive(false);
                return;
            }

            SelectionBox.gameObject.SetActive(true);
            _selectedThing = tile.Building;
            _selectedThing.IsSelected = true;
            SetSelectionBox(_selectedThing.Center, _selectedThing.Width, _selectedThing.Height, _selectedThing.Orientation);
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