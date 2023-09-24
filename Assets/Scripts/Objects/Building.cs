using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : Object, ISelectable
{
    public BuildingType BuildingType;

    public bool IsSelected { get; set; }
}
