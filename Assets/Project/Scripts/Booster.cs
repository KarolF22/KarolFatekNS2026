using System.Collections;
using UnityEngine;

public class Booster : MonoBehaviour
{
    [SerializeField] private Vector2 boostSpeed;
    [SerializeField] private float boostDuration = 0.2f;

    private PlayerController playerController;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!playerController)
            {
                playerController = other.GetComponent<PlayerController>();
            }
            
            if (!playerController.isDashing)
            {
                StartCoroutine(Boost(other.gameObject, playerController));
            }
        }
    }

    private IEnumerator Boost(GameObject player, PlayerController playerController)
    {
        playerController.DisableMovementInputActions();
        player.GetComponent<Rigidbody2D>().velocity = boostSpeed;
        yield return new WaitForSeconds(boostDuration);
        playerController.EnableMovementInputActions();
    }
}
