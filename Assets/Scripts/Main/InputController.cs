using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public Engine Engine;

    public Player Player;

    public CameraController CameraController;

    private Vector2 _lastDirection;

    private LayerMask _ignoreInteractionMask;

    private Object _lastInteractableObject;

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
            if (horizontal != 0 || vertical != 0)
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

        if (Input.GetKeyDown(KeyCode.I))
        {
            Engine.InterfaceController.InventoryInterface.ToggleInventoryUI();
        }
    }

    private void CheckForInteraction()
    {
        Vector2 playerPos = Player.transform.position;
        var linecastEnd = playerPos + Constants.TileSize * _lastDirection;
        Debug.DrawLine(playerPos, linecastEnd, Color.red, 5f);
        var hit = Physics2D.Linecast(playerPos, linecastEnd, _ignoreInteractionMask);

        if (hit.collider != null && hit.collider.tag.Equals("InteractibleObject"))
        {
            var obj = hit.collider.GetComponent<Object>();
            if (_lastInteractableObject != null && _lastInteractableObject != obj)
            {
                _lastInteractableObject.GetComponent<SpriteRenderer>().material.SetInt("_IsSelected", 0);
            }

            _lastInteractableObject = obj;

            obj.GetComponent<SpriteRenderer>().material.SetInt("_IsSelected", 1);

            if (Input.GetKeyDown(KeyCode.E))
            {
                Player.InteractWithObject(obj);
            }         
        }
        else
        {
            if (_lastInteractableObject != null)
            {
                _lastInteractableObject.GetComponent<SpriteRenderer>().material.SetInt("_IsSelected", 0);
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
