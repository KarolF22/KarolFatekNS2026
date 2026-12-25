using System;
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField, Tooltip("check if you want next level in building scenes")] private bool shouldLoadNextLevel;
    [SerializeField] private string nextLevelName = "level1";
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (shouldLoadNextLevel)
            {
                SceneController.instance.LoadNextLevel();
            }
            else
            {
                SceneController.instance.LoadLevel(nextLevelName);
            }
        }
    }
}
