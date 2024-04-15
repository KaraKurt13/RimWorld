using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public bool IsLocked = true;

    [SerializeField]
    private Sprite _closed, _opened;

    [SerializeField] 
    private SpriteRenderer _renderer;

    [SerializeField]
    private BoxCollider2D _collider;

    public void ToggleDoor()
    {
        IsLocked = !IsLocked;
        switch (IsLocked)
        {
            case true:
                {
                    _renderer.sprite = _closed;
                    _collider.enabled = true;
                    gameObject.layer = LayerMask.NameToLayer("VisionBlock");
                    break;
                }

            case false:
                {
                    _renderer.sprite = _opened;
                    _collider.enabled = false;
                    gameObject.layer = LayerMask.NameToLayer("Default");
                    break;
                }
        }
        Debug.Log(IsLocked + "   " + gameObject.layer);
    }
}
