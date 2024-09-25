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
        Player.Animator.SetFloat("X", direction.x);
        Player.Animator.SetFloat("Y", direction.y);
        Player.RigidBody.MovePosition(Player.RigidBody.position + direction * MoveSpeed * Time.deltaTime);
        Player.CancelAction();
    }
}
