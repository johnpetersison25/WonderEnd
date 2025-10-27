using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartTransition : MonoBehaviour
{
    [SerializeField] private Animator animStartTransition;
    [SerializeField] private GameObject last;

    private void Start()
    {
        last.SetActive(false);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            last.SetActive(true);

            if (animStartTransition != null)
            {
                animStartTransition.SetTrigger("StartTransition");
            }
            Time.timeScale = 1; ;
        }
    }

}
