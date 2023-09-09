using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Player Player;

    public float MoveSpeed;

    void Start()
    {
        Player = GetComponent<Player>();
        MoveSpeed = 20f;
    }

    // Update is called once per frame
    void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(horizontal, vertical);

        Player.RigidBody.MovePosition(Player.RigidBody.position + movement * MoveSpeed * Time.deltaTime);
    }
}
