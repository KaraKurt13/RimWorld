using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionManager : MonoBehaviour
{
    public Engine Engine;

    public SelectionInterface SelectionInterface;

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

        if(Input.GetMouseButtonDown(0) && tile != null)
        {
            SelectionInterface.DisplayObjectInformation(tile);
        }
    }
}
