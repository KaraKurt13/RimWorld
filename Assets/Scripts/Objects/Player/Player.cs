using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public void InteractWithObject(Building obj)
    {
        Debug.Log(obj.name + " interaction");
    }
}
