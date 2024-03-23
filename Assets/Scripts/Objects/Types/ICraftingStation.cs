using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICraftingStation
{
    public List<ItemTypeEnum> CraftableItems { get; set; }
}
