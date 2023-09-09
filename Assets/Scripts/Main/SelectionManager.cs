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
        var mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        SelectionInterface.DisplayTileInformation(Engine.World.GetTile(mousePosition));
        
    }
}
