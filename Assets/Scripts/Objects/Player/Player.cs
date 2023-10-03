using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public ItemsContainer Inventory;

    public void Init()
    {
        Inventory = new ItemsContainer(18);
    }

    public void InteractWithObject(Object obj)
    {
        switch (obj.ObjectType)
        {
            case ObjectTypeEnum.Building:
                {
                    var building = obj.GetComponent<Building>();
                    //if(building.BuildingType.)
                    break; 
                }

            case ObjectTypeEnum.DroppedItem:
                {
                    var droppedItem = obj.GetComponent<DroppedItem>();
                    droppedItem.PickUp(Inventory);
                    Debug.Log(Inventory.Container.Count);
                    break;
                }

        }
        
    }
}
