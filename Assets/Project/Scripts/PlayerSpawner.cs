using Cinemachine;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject player;

    private void Start()
    {
        GameObject createdPlayer = Instantiate(player, transform.position, Quaternion.identity, null);
        createdPlayer.GetComponent<GameController>().SetSpawnPoint(transform);
        
        GameObject.FindGameObjectWithTag("Camera").GetComponent<CinemachineVirtualCamera>().Follow =
            createdPlayer.transform;
    }
}
