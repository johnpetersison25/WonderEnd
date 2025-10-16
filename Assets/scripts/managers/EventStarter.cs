using UnityEngine;
using UnityEngine.Events;

public class EventStarter : MonoBehaviour
{
    [Header("START")]
    [SerializeField] UnityEvent toEnable;
    [Header("ENDING")]
    [SerializeField] UnityEvent toDisable;

    public void EnableEvent()
    {
        toEnable.Invoke();
    }

    public void DisableEvent()
    {
        toDisable.Invoke();
    }
}
