using System.Collections;
using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [Header("Object Settings")] 
    [SerializeField] protected float speed;
    [SerializeField] protected GameObject points;
    [SerializeField] protected float waitTime;

    protected Vector3 _targetPos;
    protected Rigidbody2D _rb;
    protected Vector3 _moveDirection;

    protected Transform[] _pointsArray;
    protected int _currentIndex;
    protected int _direction = 1;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        FullFillArrayPoints();

        DirectionCalculate();
    }

    private void FullFillArrayPoints()
    {
        _pointsArray = new Transform[points.transform.childCount];
        for (int i = 0; i < _pointsArray.Length; i++)
        {
            _pointsArray[i] = points.transform.GetChild(i);
        }
        _targetPos = _pointsArray[0].transform.position;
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
}
