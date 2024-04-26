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
}
