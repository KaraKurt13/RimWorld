using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class Door : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.Door;

        public bool IsLocked = true;

        private Sprite _opened, _closed; // Maybe later just replace with toggling animation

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
                        _renderer.gameObject.layer = LayerMask.NameToLayer("VisionBlock");
                        break;
                    }

                case false:
                    {
                        _renderer.sprite = _opened;
                        _collider.enabled = false;
                        _renderer.gameObject.layer = LayerMask.NameToLayer("Default");
                        break;
                    }
            }
            Debug.Log(IsLocked + "   " + _renderer.gameObject.layer);
        }

        public Door(SpriteRenderer renderer, Sprite openedSprite, Sprite closedSprite)
        {
            _opened = openedSprite;
            _closed = closedSprite;
        }
    }
}