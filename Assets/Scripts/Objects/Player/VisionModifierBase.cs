using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class VisionModifierBase
{
    public Player Player;

    public abstract int ModifierValue { get; }

    public VisionModifierBase(Player player)
    {
        Player = player;
    }
}
