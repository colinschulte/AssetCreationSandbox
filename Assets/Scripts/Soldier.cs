using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Soldier : MonoBehaviour
{
    public Animator animator;
    public AssetCreationInputs inputs;
    //public CharacterController controller;
    public Rigidbody2D rigidBody;

    private InputAction move;
    private InputAction attack;
    private bool isFlipped;

    // Start is called before the first frame update
    private void Start()
    {
        inputs = new AssetCreationInputs();
        move = inputs.Player.Move;
        move.Enable();
        attack = inputs.Player.Fire;
        attack.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        attack.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 moveDirection = move.ReadValue<Vector2>();
        if(moveDirection.x > 0 && !isFlipped)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            isFlipped = true;
        }
        if (moveDirection.x < 0 && isFlipped)
        {
            transform.localScale = Vector3.one;
            isFlipped = false;
        }
        rigidBody.velocity = new Vector2(moveDirection.x, 0) * 0.5f;
        //new Vector2(transform.position.x, transform.position.y) + moveDirection * 10;
        //.Move(move.ReadValue<Vector2>());

        if (move.IsPressed())
        {
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }
    private void Update()
    {
        if (attack.triggered)
        {
            animator.SetTrigger("buttonPressed");
        }
    }
}
