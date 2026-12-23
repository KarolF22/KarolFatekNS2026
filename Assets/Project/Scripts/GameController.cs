using System;
using System.Collections;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float respawnDelay;
    [SerializeField] private GameObject playerVisual;

    private PlayerController playerController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Red"))
        {
            Die();
        }
    }

    private void Die()
    {
        StartCoroutine(Respawn());
    }
    
    private IEnumerator Respawn()
    {
        playerVisual.SetActive(false);
        playerController.DisableMovementInputActions();
        
        yield return new WaitForSeconds(respawnDelay);
        transform.position = spawnPoint.position;
        
        playerVisual.SetActive(true);
        playerController.EnableMovementInputActions();
    }
    
}
