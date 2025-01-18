using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public Engine Engine;

    public Player Player;

    public CameraController CameraController;

    private Vector2 _lastDirection;

    private LayerMask _ignoreInteractionMask;

    private Thing _lastInteractableObject;

    private void Start()
    {
        _ignoreInteractionMask = ~LayerMask.GetMask("Player");
    }

    private void Update()
    {
        _lastDirection = GetDirection();
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");
        var mouseScroll = Input.GetAxis("Mouse ScrollWheel");


        if(Player.PlayerMovement.IsControllable)
        {
            var isMoving = horizontal != 0 || vertical != 0;
            Player.Animator.SetBool("IsMoving", isMoving);

            if (isMoving)
            {
                var movement = new Vector2(horizontal, vertical);

                if (CameraController.IsCameraLocked)
                {
                    Player.PlayerMovement.MovePlayer(movement);
                }
                else
                {
                    CameraController.MoveCamera(movement);
                }
            }

            CheckForInteraction();

            if (mouseScroll != 0)
            {
                CameraController.ScrollCamera(mouseScroll);
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                CameraController.ToggleCameraLock();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (ItemPicker.Instance.IsActive)
            {
                ItemPicker.Hide();
                return;
            }
            if (InspectWindow.Instance.IsActive)
            {
                InspectWindow.Instance.Hide();
                return;
            }
            Engine.InterfaceController.ResetPrimaryComponent();
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            Engine.InterfaceController.SetPrimaryComponent(PrimaryInterfaceComponentEnum.Inventory);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            Engine.InterfaceController.SetPrimaryComponent(PrimaryInterfaceComponentEnum.ConstructionMenu);
        }
    }

    private void CheckForInteraction()
    {
        Vector2 playerPos = Player.transform.position;
        var linecastEnd = playerPos + Constants.TileSize * _lastDirection;
        var hits = Physics2D.LinecastAll(playerPos, linecastEnd, _ignoreInteractionMask);

        if (hits.Length != 0 && hits.Any(t => t.collider.tag.Equals("InteractibleObject")))
        {
            if (hits.Any(t => t.collider.GetComponentInParent<OrderObject>() != null))
            {
                var order = hits.First(h => h.collider.GetComponentInParent<OrderObject>() != null).collider.GetComponentInParent<OrderObject>();
                if (_lastInteractableObject != null)
                {
                    _lastInteractableObject.Renderer.material.SetInt("_IsSelected", 0);
                    _lastInteractableObject = null;
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    Player.InteractWithOrder(order);
                }

                return;
            }

            var obj = hits.First(t => t.collider.tag.Equals("InteractibleObject")).collider.GetComponentInParent<Thing>();
            if (_lastInteractableObject != null && _lastInteractableObject != obj)
            {
                _lastInteractableObject.Renderer.material.SetInt("_IsSelected", 0);
            }

            _lastInteractableObject = obj;

            obj.Renderer.material.SetInt("_IsSelected", 1);

            if (Input.GetKeyDown(KeyCode.E))
            {
                Player.InteractWithThing(obj);
            }         
        }
        else
        {
            if (_lastInteractableObject != null)
            {
                _lastInteractableObject.Renderer.material.SetInt("_IsSelected", 0);
                _lastInteractableObject = null;
            }
        }
    }

    private Vector2 GetDirection()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");
        Vector2 direction;

        if (vertical != 0)
        {
            direction = vertical > 0 ? Vector2.up : Vector2.down;
            return direction;
        }

        if (horizontal != 0)
        {
            direction = horizontal > 0 ? Vector2.right : Vector2.left;
            return direction;
        }

        return _lastDirection;
    }
}
