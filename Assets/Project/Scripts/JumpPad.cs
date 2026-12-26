using UnityEngine;

public class JumpPad : MonoBehaviour
{
   [SerializeField] private float force;
   private void OnTriggerEnter2D(Collider2D other)
   {
      if (other.CompareTag("Player"))
      {
         Rigidbody2D playerRB = other.GetComponent<Rigidbody2D>();
         playerRB.velocity = new Vector2(playerRB.velocity.x, force);
         other.GetComponent<PlayerController>().BonusDoubleJump();
      }
   }
}
