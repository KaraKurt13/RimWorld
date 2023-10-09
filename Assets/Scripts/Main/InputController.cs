using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public Engine Engine;

    public Player Player;

    public CameraController CameraController;

    private Vector2 _lastDirection;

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

            if (mouseScroll != 0)
            {
                CameraController.ScrollCamera(mouseScroll);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                var playerPos = Player.transform.position;
                var hit = Physics2D.Raycast(playerPos, _lastDirection, Constants.TileSize);
                if (hit.collider != null && hit.collider.tag.Equals("InteractibleObject"))
                {
                    Player.InteractWithObject(hit.collider.GetComponent<Object>());
                }
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                CameraController.ToggleCameraLock();
            }
        }

        if(Input.GetKeyDown(KeyCode.I))
        {
            Engine.InterfaceController.InventoryInterface.ToggleInventoryUI();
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
