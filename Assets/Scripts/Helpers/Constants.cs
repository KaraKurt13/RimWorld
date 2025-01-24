using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Constants
{
    public static readonly Dictionary<ItemRarity, Color> RarityColors = new()
    {
        { ItemRarity.None, Color.white },
        { ItemRarity.Common, Color.grey },
        { ItemRarity.Uncommon, Color.green },
        { ItemRarity.Rare, Color.cyan },
        { ItemRarity.Epic, Color.magenta },
        { ItemRarity.Cosmic, Color.yellow },
    };

    public static float TileSize = 0.24f;

    public static float FollowingRange = 0.2f;

    public static float GetOrientationRotation(ThingOrientation orientation)
    {
        switch (orientation)
        {
            case ThingOrientation.E:
                return 0f;
            case ThingOrientation.N:
                return 90f;
            case ThingOrientation.W:
                return 180f;
            case ThingOrientation.S:
                return 270f;
        }

        return 0f;
    }
}
