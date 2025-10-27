using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManage : MonoBehaviour
{
    [SerializeField] private Animator animTransition;
    [SerializeField] private float transitionDuration = 1f;
    [SerializeField] private int nextSceneIndex;


   
    private IEnumerator LoadLevel(int targetSceneIndex)
    {
        if(animTransition != null)
        {
            animTransition.SetTrigger("StartTransition");
        }

        AudioManager audi = GameObject.FindWithTag("AudioManager").GetComponent<AudioManager>();
        audi.FadeOutMusicAndLoadScene();

        Time.timeScale = 1;
        yield return new WaitForSeconds(transitionDuration);

        SceneManager.LoadScene(targetSceneIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(LoadLevel(nextSceneIndex));
        }
    }

    public void SwitchScene(int sceneIndex)
    {
        StartCoroutine(LoadLevel(sceneIndex));
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
