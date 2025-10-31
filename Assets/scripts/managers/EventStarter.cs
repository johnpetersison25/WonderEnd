using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EventStarter : MonoBehaviour
{
    [Header("START")]
    [SerializeField] UnityEvent toEnable;
    [Header("ENDING")]
    [SerializeField] UnityEvent toDisable;
    [Header("Enable to Destroy this GameObject")]
    [SerializeField] private bool destroyThisObject = false;
    [Header("Enable if this is the only Script ")]
    [SerializeField] private bool StartEvent = false;

    public void EnableEvent()
    {
        toEnable.Invoke();
    }

    public void DisableEvent()
    {
        toDisable.Invoke();
        if(destroyThisObject)
        {
            StartCoroutine(ToDestroy());
        }
    }


    IEnumerator ToDestroy()
    {
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if (StartEvent)
            {
                EnableEvent();

                if (destroyThisObject)
                {
                    StartCoroutine(ToDestroy());
                }
            }
        }
    }
}
