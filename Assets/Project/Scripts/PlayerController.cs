using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movemementSpeed;
    
    
    private float _moveVector;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(_moveVector * movemementSpeed, rb.velocity.y);
    }


    //  Inputs
    public void OnMove(InputAction.CallbackContext ctx)
    {
        _moveVector = ctx.ReadValue<float>();

        flipCharacter();
    }

    private void flipCharacter()
    {
        if (_moveVector >= 0)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
}
