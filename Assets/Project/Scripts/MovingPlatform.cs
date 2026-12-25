using UnityEngine;

public class MovingPlatform : MovingObject
{
    [Header("Platform settings")]
    [SerializeField] private BoxCollider2D platformCollider;

    private PlayerController _playerController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_playerController)
        {
            _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        }
        if (other.gameObject.CompareTag("Player"))
        {
            _playerController.SetPlatformRef(ref _rb);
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
