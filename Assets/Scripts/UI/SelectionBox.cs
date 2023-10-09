using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectionBox : MonoBehaviour
{
    public Transform Transform;

    public SpriteRenderer SpriteRenderer;

    public void ResetSize()
    {
        SpriteRenderer.size = new Vector2(Constants.TileSize, Constants.TileSize);
    }
}
