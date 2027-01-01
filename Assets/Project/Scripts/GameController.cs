using System.Collections;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private float respawnDelay;
    [SerializeField] private GameObject playerVisual;
    [SerializeField] private ParticleSystem dieParticle;
    [SerializeField] private ParticleSystem spawnParticle;

	private Transform spawnPoint;
    private PlayerController playerController;
    private Animator cameraShake;
    


    public void SetSpawnPoint(Transform spawn)
    {
        spawnPoint = spawn;
    }
    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        cameraShake = GameObject.FindGameObjectWithTag("Camera").GetComponent<Animator>();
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
        
		cameraShake.SetTrigger("Shake");
        ParticleSystem particle = Instantiate(dieParticle, transform.position, Quaternion.identity);
        Destroy(particle.gameObject, particle.main.duration + particle.main.startLifetime.constantMax);
        

        StartCoroutine(Respawn());
    }
    
    private IEnumerator Respawn()
    {
        playerVisual.SetActive(false);
        playerController.DisableMovementInputActions();
        
        yield return new WaitForSeconds(respawnDelay);
        transform.position = spawnPoint.position;

        ParticleSystem particle = Instantiate(spawnParticle, transform.position, Quaternion.identity);
        Destroy(particle.gameObject, particle.main.duration + particle.main.startLifetime.constantMax);
        
        playerVisual.SetActive(true);
        playerController.EnableMovementInputActions();
    }
    
}
