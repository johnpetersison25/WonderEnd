using UnityEngine;

public enum GameState
{
    Normal,
    ChangingMap,
    PlayerWasGrabbedByGrasper
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    public GameState CurrentState { get; private set; } = GameState.Normal;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
    }

    public bool IsState(GameState state)
    {
        return CurrentState == state;
    }

    // ------------------- Debug Logging -------------------
    void Update()
    {
        Debug.Log("Current GameState: " + CurrentState);
    }
}
