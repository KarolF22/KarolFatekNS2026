using UnityEngine;

public class DoubleJumpBooster : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().BonusDoubleJump();
            Destroy(gameObject);
        }
    }
}
