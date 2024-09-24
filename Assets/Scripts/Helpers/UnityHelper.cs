using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UnityHelper
{
    public static void DestroyAllChildren(Transform transform)
    {
        foreach (Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }
    }

    public static Vector3 GetMouseToWorldPosition()
    {
        var mousePos = Input.mousePosition;
        mousePos.z = Camera.main.transform.position.z * -1; // ?????????? WHY?
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        return position;
    }
}
