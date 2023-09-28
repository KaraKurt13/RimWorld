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
        mousePos.z = 3; // ?????????? WHY?
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);
        SelectionInterface.DisplayTileInformation(Engine.CurrentWorld.GetTile(tile.X,tile.Y));

        if(Input.GetMouseButtonDown(0))
        {
            SelectionInterface.DisplayObjectInformation(tile);
        }
    }
}
