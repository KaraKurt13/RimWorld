using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SelectionInterface : MonoBehaviour
{
    public InterfaceController InterfaceController;

    public TileInformationUI TileInformation;

    public SelectionBox SelectionBox;

    public void DisplayTileInformation(Tile tile)
    {
        if (tile.HasBuilding())
        {
            TileInformation.BuildingTileText.gameObject.SetActive(true);
            TileInformation.BuildingTileText.text = tile.Object.Name;
        }
        else
        {
            TileInformation.BuildingTileText.gameObject.SetActive(false);
        }

        if(tile.HasFloor())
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
        if (tile.Object == null)
        {
            SelectionBox.gameObject.SetActive(false);
            return;
        }

        SelectionBox.gameObject.SetActive(true);
        SetSelectionBox(tile.Object.Center,tile.Object.Width,tile.Object.Height);
    }

    private void SetSelectionBox(Vector2 center,int width,int height)
    {
        SelectionBox.Transform.position = center;
        var size = new Vector2(Constants.TileSize * width, Constants.TileSize * height);
        SelectionBox.SpriteRenderer.size = size;
    }
}
