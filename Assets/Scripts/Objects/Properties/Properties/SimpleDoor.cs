using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SimpleDoor : DoorProperty
    {
        public override PropertyEnum Type => PropertyEnum.SimpleDoor;

        public bool IsLocked = true;

        public bool IsOxygenConductive; // Later add condition value for different doors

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
                        _collider.gameObject.layer = LayerMask.NameToLayer("VisionBlock");
                        break;
                    }

                case false:
                    {
                        _renderer.sprite = _opened;
                        _collider.enabled = false;
                        _collider.gameObject.layer = LayerMask.NameToLayer("Default");
                        break;
                    }
            }
        }

        public SimpleDoor(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
            _opened = thing.AltStateSprites["Opened"];
            _closed = thing.AltStateSprites["Closed"];
            _renderer = thing.Renderer;
            _collider = thing.Collider;
        }
    }
}