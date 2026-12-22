using System;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Settings")] 
    [SerializeField] private Transform posA;
    [SerializeField] private Transform posB;
    [SerializeField] private float speed;

    private Vector3 _targetPos;
    private Rigidbody2D _rb;
    private Vector2 _moveDirection;
    private PlayerController playerController;

    private void Start()
    {
        _targetPos = posB.position;
        _rb = GetComponent<Rigidbody2D>();
        SetMoveDirection();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, posA.position) < 0.05f)
        {
            _targetPos = posB.position;
            SetMoveDirection();
        }
        if (Vector2.Distance(transform.position, posB.position) < 0.05f)
        {
            _targetPos = posA.position;
            SetMoveDirection();
        }
    }

    private void FixedUpdate()
    {
        _rb.velocity = _moveDirection * speed;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!isActiveAndEnabled) return;
        if (other.CompareTag("Player"))
        {
            //other.transform.parent = this.transform;
            playerController.SetPlatformRef(ref _rb);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(!isActiveAndEnabled) return;
        if (other.CompareTag("Player"))
        {
            playerController.ClearPlatformRef();
        }
    }

    private void SetMoveDirection()
    {
        _moveDirection = (_targetPos - transform.position).normalized;
    }
}
