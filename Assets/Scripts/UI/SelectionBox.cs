using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectionBox : MonoBehaviour
{
    public Transform Transform;

    public SpriteRenderer SpriteRenderer;

    private static float _defaultWidth = 0.24f, _defaultHeight = 0.24f;

    public void ResetSize()
    {
        SpriteRenderer.size = new Vector2(_defaultWidth, _defaultHeight);
    }
}
