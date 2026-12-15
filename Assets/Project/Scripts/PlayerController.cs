using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movemementSpeed = 10;
    [SerializeField] private float jumpForce = 10;
    
    [SerializeField] private float gravityMultiplier = 2f;
    [SerializeField] private LayerMask groundLayer;
    
    
    private float _moveVector;
    private Rigidbody2D _rb;
    private BoxCollider2D _playerCollider;
    private bool hasDoubleJump;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        Move();
        if (_rb.velocity.y < 0)
        {
            _rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode2D.Force);
        }
    }

    private void Move()
    {
        _rb.velocity = new Vector2(_moveVector * movemementSpeed, _rb.velocity.y);
    }


    //start  Inputs
    public void OnMove(InputAction.CallbackContext ctx)
    {
        _moveVector = ctx.ReadValue<float>();

        flipCharacter();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        
        if (isGrounded())
        {
            Jump();
            hasDoubleJump = true;
        }
        else if (hasDoubleJump)
        {
            Jump();
            hasDoubleJump = false;
        }
    }

    private void Jump()
    {
        _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
    }
    //end   Inputs
    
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

    private bool isGrounded()
    {
        RaycastHit2D rayCast = Physics2D.BoxCast(_playerCollider.bounds.center, _playerCollider.bounds.size, 0,
            Vector2.down, 0.1f, groundLayer);
        return rayCast.collider != null;
    }
}
