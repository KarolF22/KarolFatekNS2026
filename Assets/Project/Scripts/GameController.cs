using System;
using System.Collections;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private float respawnDelay;
    [SerializeField] private GameObject playerVisual;
    [SerializeField] private ParticleSystem dieParticle;

	private Transform spawnPoint;
    private PlayerController playerController;


    public void SetSpawnPoint(Transform spawn)
    {
        spawnPoint = spawn;
    }
    private void Start()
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

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("LevelShape"))
        {
            Die();
        }
    }

    private void Die()
    {
        if(!gameObject.activeInHierarchy) return;
        Instantiate(dieParticle, transform.position, Quaternion.identity);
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
