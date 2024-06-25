using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Player Player;

    public float MoveSpeed;

    public bool IsControllable;

    void Start()
    {
        Player = GetComponent<Player>();
        MoveSpeed = 4f;
    }

    public void MovePlayer(Vector2 direction)
    {
        Player.RigidBody.MovePosition(Player.RigidBody.position + direction * MoveSpeed * Time.deltaTime);
        Player.CancelAction();
    }
}
