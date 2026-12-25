using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    [SerializeField] private Animator sceneTransitionAnimator;
    [SerializeField] private float sceneLoadDelay = 0.4f;

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void LoadNextLevel()
    {
        StartCoroutine(LoadLevelWithAnimation(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public void LoadLevel(string levelName)
    {
        StartCoroutine(LoadLevelWithAnimation(levelName));
    }

    private IEnumerator LoadLevelWithAnimation(string levelName)
    {
        sceneTransitionAnimator.SetTrigger("End");
        yield return new WaitForSeconds(sceneLoadDelay);
        SceneManager.LoadSceneAsync(levelName);
        sceneTransitionAnimator.SetTrigger("Start");
        
    }
    
    private IEnumerator LoadLevelWithAnimation(int levelIndex)
    {
        sceneTransitionAnimator.SetTrigger("End");
        yield return new WaitForSeconds(sceneLoadDelay);
        SceneManager.LoadSceneAsync(levelIndex);
        sceneTransitionAnimator.SetTrigger("Start");
        
    }
}
