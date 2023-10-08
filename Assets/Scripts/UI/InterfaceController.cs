using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterfaceController : MonoBehaviour
{
    public Engine Engine;

    public SelectionInterface SelectionInterface;

    public InventoryInterface InventoryInterface;

    public void Init()
    {
        InventoryInterface.Init();
    }
}
