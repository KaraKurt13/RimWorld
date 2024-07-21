using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class VisionModifierBase
{
    public Player Player;

    public abstract VisionModifierTypeEnum Type { get; }

    public int ModifierValue { get; protected set; }

    public VisionModifierBase(Player player)
    {
        Player = player;
    }
}
