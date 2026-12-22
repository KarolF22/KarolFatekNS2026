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
    private PlayerController playerController;
    private Vector3 moveDirection;

    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _targetPos = posB.position;
        DirectionCalculate();
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, posA.position) < 0.05f)
        {
            _targetPos = posB.position;
            DirectionCalculate();
        }
        if (Vector2.Distance(transform.position, posB.position) < 0.05f)
        {
            _targetPos = posA.position;
            DirectionCalculate();
        }
    }

    private void FixedUpdate()
    {
        _rb.velocity = moveDirection * speed;
    }

    private void DirectionCalculate()
    {
        moveDirection = (_targetPos - transform.position).normalized;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerController.SetPlatformRef(ref _rb);
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerController.ClearPlatformRef();
        }
    }

}
