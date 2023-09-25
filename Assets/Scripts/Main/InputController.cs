using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public Engine Engine;

    public Player Player;

    private Vector2 _lastDirection;

    private void Update()
    {
        _lastDirection = GetDirection();
        if (Input.GetKeyDown(KeyCode.E))
        {
            var playerPos = Player.transform.position;
            var hit = Physics2D.Raycast(playerPos, _lastDirection, 0.24f);
            if (hit.collider != null && hit.collider.tag.Equals("InteractibleObject"))
            {
                Player.InteractWithObject(hit.collider.GetComponent<Building>());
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
