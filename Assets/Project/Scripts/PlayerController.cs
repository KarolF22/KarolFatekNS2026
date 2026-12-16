
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private float gravityMultiplier = 2f;
    
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpErrorSize = 0.1f;
    
    [Header("Wall Jump")]
    [SerializeField] private float wallJumpForceX = 10f;
    [SerializeField] private float wallJumpForceY = 10f;
    [SerializeField] private float wallSlidingForce = 10f;
    
    
    [Header("Other")]
    [SerializeField] private LayerMask groundLayer;
    
    
    private float _moveVector;
    private Rigidbody2D _rb;
    private BoxCollider2D _playerCollider;
    private bool _hasDoubleJump;
    private bool _hasErrorJump;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        Move();
        PlayerFalling();
        SlidingOnWall();
    }

    private void PlayerFalling()
    {
        if (_rb.velocity.y < 0)
        {
            ApplyGravityMultiplier();
            StartCoroutine(JumpingError());
        }
    }

    private IEnumerator JumpingError()
    {
        _hasErrorJump = true;
        yield return new WaitForSeconds(jumpErrorSize);
        _hasErrorJump = false;
    }
    private void ApplyGravityMultiplier()
    {
        _rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode2D.Force);
    }

    private void Move()
    {
        _rb.velocity = new Vector2(_moveVector * movementSpeed, _rb.velocity.y);
    }


    //start  Inputs
    public void OnMove(InputAction.CallbackContext ctx)
    {
        _moveVector = ctx.ReadValue<float>();

        FlipCharacter();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        //  higher jumps when holding jump button
        if (ctx.canceled && _rb.velocity.y > 0)
        {
            _rb.velocity = new Vector2(_rb.velocity.x, _rb.velocity.y / 2.5f);
        }
        
        if (!ctx.started) return;

        //  ground or wall
        if (OnWall() && !IsGrounded())
        {
            _rb.AddForce(new Vector2(-Mathf.Sign(transform.localScale.x) * wallJumpForceX * movementSpeed, wallJumpForceY * jumpForce));
        }
        else if (IsGrounded())
        {
            Jump();
            _hasDoubleJump = true;
        }
        
        //  in the air
        else if(_hasErrorJump)
        {
            Jump();
        }
        else if (_hasDoubleJump)
        {
            Jump();
            _hasDoubleJump = false;
        }
    }

    private void Jump()
    {
        _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
    }
    //end   Inputs
    
    private void FlipCharacter()
    {
        transform.localScale = _moveVector >= 0 ? Vector3.one : new Vector3(-1, 1, 1);
    }

    private bool IsGrounded()
    {
        RaycastHit2D rayCast = Physics2D.BoxCast(_playerCollider.bounds.center, _playerCollider.bounds.size, 0,
            Vector2.down, 0.1f, groundLayer);
        return rayCast.collider != null;
    }
    
    private bool OnWall()
    {
        RaycastHit2D rayCast = Physics2D.BoxCast(_playerCollider.bounds.center, _playerCollider.bounds.size, 0,
            new Vector2(transform.localScale.x, 0), 0.1f, groundLayer);
        return rayCast.collider != null;
    }

    private void SlidingOnWall()
    {
        if (OnWall() && !IsGrounded())
        {
            _rb.velocity = new Vector2(_rb.velocity.x, -wallSlidingForce);
            //_rb.AddForce(new Vector2(0, -wallSlidingForce), ForceMode2D.Force);
            //Debug.Log("??");
        }
    }
}
