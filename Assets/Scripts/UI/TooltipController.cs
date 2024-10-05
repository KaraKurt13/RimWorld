using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TooltipController : MonoBehaviour
{
    public static TooltipController Instance;

    void Start()
    {
        Instance = this;
    }
}
