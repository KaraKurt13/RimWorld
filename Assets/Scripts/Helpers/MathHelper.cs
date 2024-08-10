using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public static class MathHelper
{
    public static bool TryChance(float chance)
    {
        var random = Random.Range(0, 1f);
        if (chance >= random)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
