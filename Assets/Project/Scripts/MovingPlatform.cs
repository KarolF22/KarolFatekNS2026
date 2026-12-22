using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Settings")] 
    [SerializeField] private float speed;
    [SerializeField] private GameObject points;
    [SerializeField] private float waitTime;
    [SerializeField] private BoxCollider2D platformCollider;

    private Vector3 _targetPos;
    private Rigidbody2D _rb;
    private PlayerController _playerController;
    private Vector3 _moveDirection;

    private Transform[] _pointsArray;
    private int _currentIndex;
    private int _direction = 1;
    
    

    private void Awake()
    {
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _rb = GetComponent<Rigidbody2D>();

        _pointsArray = new Transform[points.transform.childCount];
        for (int i = 0; i < _pointsArray.Length; i++)
        {
            _pointsArray[i] = points.transform.GetChild(i);
        }
    }

    private void Start()
    {
        _targetPos = _pointsArray[0].transform.position;
        DirectionCalculate();
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, _targetPos) < 0.05f)
        {
            NextPoint();
        }
    }

    private void NextPoint()
    {
        transform.position = _targetPos;
        _moveDirection = Vector3.zero;
        
        if (_currentIndex == _pointsArray.Length - 1)
        {
            _direction = -1;
        }
        if (_currentIndex == 0)
        {
            _direction = 1;
        }
        
        _currentIndex += _direction;
        _targetPos = _pointsArray[_currentIndex].transform.position;
        
        StartCoroutine(WaitPoint());
    }

    private IEnumerator WaitPoint()
    {
        yield return new WaitForSeconds(waitTime);
        DirectionCalculate();
    }
    private void FixedUpdate()
    {
        _rb.velocity = _moveDirection * speed;
    }

    private void DirectionCalculate()
    {
        _moveDirection = (_targetPos - transform.position).normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _playerController.SetPlatformRef(ref _rb);
            Debug.Log("OnPlatform");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _playerController.ClearPlatformRef();
        }
    }

}
