
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private float gravityMultiplier = 2f;
    
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float coyoteTime = 0.1f;
    
    [Header("Wall Jump")]
    [SerializeField] private float wallJumpForceX = 10f;
    [SerializeField] private float wallJumpForceY = 10f;
    [SerializeField] private float wallSlidingForce = 10f;
    
    [Header("Dash")]
    [SerializeField] private float dashDelay = 0.5f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float dashSpeed = 20f;
    
    [Header("Other")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeReference] private Rigidbody2D platformRB;
    
    public bool isDashing { get; private set; }
    
    private float _moveVector;
    private Rigidbody2D _rb;
    private BoxCollider2D _playerCollider;
    private bool _hasDoubleJump;
    private bool _hasCoyoteJump;
    private bool _canDash;
    private float _coyoteCounter;
    private bool _shouldMove = true;

    

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = GetComponent<BoxCollider2D>();
        _canDash = true;
    }

    private void FixedUpdate()
    {
        if(isDashing) return;
        Move();
        ApplyGravityMultiplier();
        SlidingOnWall();
        CoyoteTime();
    }
    
    public void SetPlatformRef(ref Rigidbody2D platformRB)
    {
        this.platformRB = platformRB;
    }
    public void ClearPlatformRef()
    {
        this.platformRB = null;
    }
    
    public void BonusDoubleJump()
    {
        _hasDoubleJump = true;
    }
    
    public void DisableMovementInputActions()
    {
        GetComponent<PlayerInput>().actions["Move"].Disable();
        GetComponent<PlayerInput>().actions["Jump"].Disable();
        _shouldMove = false;
    }
    
    public void EnableMovementInputActions()
    {
        GetComponent<PlayerInput>().actions["Move"].Enable();
        GetComponent<PlayerInput>().actions["Jump"].Enable();
        _shouldMove = true;
    }

    //start  Inputs
    public void OnMove(InputAction.CallbackContext ctx)
    {
        _moveVector = ctx.ReadValue<float>();

        FlipCharacter();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        ClearPlatformRef();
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
        else if(_hasCoyoteJump)
        {
            Jump();
            _hasDoubleJump = true;
        }
        else if (_hasDoubleJump)
        {
            Jump();
            _hasDoubleJump = false;
        }
    }

    public void OnDash(InputAction.CallbackContext ctx)
    {
        if(!ctx.started || !_canDash) return;
        StartCoroutine(Dash());
    }
    //end   Inputs

    private IEnumerator Dash()
    {
        DisableMovementInputActions();
        _canDash = false;
        isDashing = true;
        float direction = transform.localScale.x;
        float originalGravityScale = _rb.gravityScale;
        _rb.gravityScale = 0;
        //_rb.velocity = Vector2.zero;
        _rb.velocity = new Vector2(dashSpeed * direction, 0);

        yield return new WaitForSeconds(dashDuration);
        _rb.gravityScale = originalGravityScale;
        EnableMovementInputActions();
        isDashing = false;

        yield return new WaitForSeconds(dashDelay);
        _canDash = true;
    }

    private void CoyoteTime()
    {
        if (IsGrounded() || OnWall())
        {
            _coyoteCounter = coyoteTime;
        }
        else
        {
            _coyoteCounter = Mathf.Max(0f, _coyoteCounter - Time.fixedDeltaTime);
        }

        _hasCoyoteJump = _coyoteCounter > 0f;
    }
    private void ApplyGravityMultiplier()
    {
        if (_rb.velocity.y < 0)
        {
            _rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode2D.Force);
        }
    }

    private void Move()
    {
        if (!_shouldMove) return;
        
        Vector2 newVelocity = new Vector2(_moveVector * movementSpeed, _rb.velocity.y);
        if(platformRB)
        {
            newVelocity += new Vector2(platformRB.velocity.x, 0);
            _rb.gravityScale = 50;
        }
        else
        {
            _rb.gravityScale = 3.5f;
        }
        _rb.velocity = newVelocity;
    }
    
    private void Jump()
    {
        _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
        _coyoteCounter = 0f;
    }

    private void FlipCharacter()
    {
        if (_moveVector > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if(_moveVector < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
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
            _rb.velocity = new Vector2(_rb.velocity.x, -wallSlidingForce * _rb.gravityScale);
            //_rb.AddForce(new Vector2(0, -wallSlidingForce), ForceMode2D.Force);
            //Debug.Log("??");
        }
    }
}
