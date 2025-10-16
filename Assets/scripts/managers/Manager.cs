using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    [SerializeField] private int sceneIndex;

    public void SwitchScene(int index)
    {
        SceneManager.LoadSceneAsync(index);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            SceneManager.LoadSceneAsync(sceneIndex);
        }
        
    }
}
